<#
.SYNOPSIS
    Compila la solución, arranca la API y abre dos clientes WinForms para probar la sincronización entre sedes.
.DESCRIPTION
    Requisitos: SDK de .NET 10 y SQL Server LocalDB. La API crea la base de datos "AgendaClinic" en LocalDB
    y carga citas de demostración. En cada cliente, elija una sede distinta en "Actuar como".
.EXAMPLE
    powershell -ExecutionPolicy Bypass -File .\scripts\run-demo.ps1
#>
param(
    [int]$Clients = 2,
    [string]$ApiUrl = "http://localhost:5138"
)

$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $PSScriptRoot

function Test-Api {
    try {
        Invoke-WebRequest "$ApiUrl/openapi/v1.json" -UseBasicParsing -TimeoutSec 2 | Out-Null
        return $true
    } catch {
        return $false
    }
}

$api = $null
if (Test-Api) {
    Write-Host "La API ya está en ejecución en $ApiUrl; se reutiliza." -ForegroundColor Yellow
    $projects = @("src\AgendaClinic.WinForms\AgendaClinic.WinForms.csproj")
} else {
    $projects = @("AgendaClinic.sln")
}

foreach ($project in $projects) {
    Write-Host "Compilando $project ..." -ForegroundColor Cyan
    dotnet build (Join-Path $root $project) -c Debug -nologo -v q
    if ($LASTEXITCODE -ne 0) { throw "La compilación falló. Si Visual Studio está ejecutando la aplicación, deténgala primero." }
}

if (-not (Test-Api)) {
    Write-Host "Arrancando la API en $ApiUrl ..." -ForegroundColor Cyan
    $env:ASPNETCORE_ENVIRONMENT = "Development"
    $apiDir = Join-Path $root "src\AgendaClinic.Api\bin\Debug\net10.0"
    $log = Join-Path $env:TEMP "agendaclinic-api.log"
    $api = Start-Process (Join-Path $apiDir "AgendaClinic.Api.exe") -ArgumentList "--urls", $ApiUrl -WorkingDirectory $apiDir `
        -PassThru -WindowStyle Hidden -RedirectStandardOutput $log -RedirectStandardError "$log.err"

    $ready = $false
    for ($i = 0; $i -lt 90 -and -not $ready -and -not $api.HasExited; $i++) {
        Start-Sleep -Seconds 1
        $ready = Test-Api
    }
    if (-not $ready) {
        Write-Host "--- Últimas líneas del registro de la API ($log) ---" -ForegroundColor Yellow
        Get-Content $log, "$log.err" -Tail 15 -ErrorAction SilentlyContinue
        if (-not $api.HasExited) { Stop-Process -Id $api.Id }
        throw "La API no arrancó. Revise el error anterior y que LocalDB esté instalado (sqllocaldb info)."
    }
}

$exe = Join-Path $root "src\AgendaClinic.WinForms\bin\Debug\net48\AgendaClinic.WinForms.exe"
for ($i = 1; $i -le $Clients; $i++) {
    Start-Process $exe
}

Write-Host "Listo. Swagger: $ApiUrl/swagger" -ForegroundColor Green
if ($api) {
    Read-Host "Pulse Enter aquí cuando termine, para detener la API" | Out-Null
    Stop-Process -Id $api.Id -ErrorAction SilentlyContinue
}
