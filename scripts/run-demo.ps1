<#
.SYNOPSIS
    Compila la solución, arranca la API y abre dos clientes WinForms para probar la sincronización entre sedes.
.DESCRIPTION
    Requisitos: SDK de .NET 10 y SQL Server LocalDB. La API crea la base de datos "AgendaClinic" en LocalDB
    y carga datos de demostración la primera vez. En cada cliente, elija una sede distinta en "Actuar como".
.EXAMPLE
    powershell -ExecutionPolicy Bypass -File .\scripts\run-demo.ps1
#>
param(
    [int]$Clients = 2,
    [string]$ApiUrl = "http://localhost:5138"
)

$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $PSScriptRoot

Write-Host "Compilando la solución..." -ForegroundColor Cyan
dotnet build (Join-Path $root "AgendaClinic.sln") -c Debug -nologo -v q
if ($LASTEXITCODE -ne 0) { throw "La compilación falló." }

Write-Host "Arrancando la API en $ApiUrl ..." -ForegroundColor Cyan
$env:ASPNETCORE_ENVIRONMENT = "Development"
$env:ASPNETCORE_URLS = $ApiUrl
$apiDir = Join-Path $root "src\AgendaClinic.Api\bin\Debug\net10.0"
$api = Start-Process (Join-Path $apiDir "AgendaClinic.Api.exe") -WorkingDirectory $apiDir -PassThru

$ready = $false
for ($i = 0; $i -lt 60 -and -not $ready; $i++) {
    Start-Sleep -Seconds 1
    try {
        Invoke-WebRequest "$ApiUrl/openapi/v1.json" -UseBasicParsing -TimeoutSec 2 | Out-Null
        $ready = $true
    } catch { }
}
if (-not $ready) { throw "La API no respondió en 60 s. Revise que LocalDB esté instalado (sqllocaldb info)." }

$exe = Join-Path $root "src\AgendaClinic.WinForms\bin\Debug\net48\AgendaClinic.WinForms.exe"
for ($i = 1; $i -le $Clients; $i++) {
    Start-Process $exe
}

Write-Host "Listo. Swagger: $ApiUrl/swagger  ·  Cierre esta ventana o pulse Enter para detener la API." -ForegroundColor Green
Read-Host | Out-Null
Stop-Process -Id $api.Id -ErrorAction SilentlyContinue
