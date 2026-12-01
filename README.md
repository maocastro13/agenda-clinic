# AgendaClinic

Agenda médica centralizada para clínicas con varias sedes y médicos que trabajan en varias clínicas. Evita el *overbooking* validando intervalos completos (con buffers y tiempos de traslado), sincroniza las sedes en tiempo real y federa la disponibilidad del médico con otras clínicas mediante iCalendar (`.ics`).

> Proyecto final del curso **CST450 — Programación para el desarrollo de aplicaciones** (Tiffin University) y pieza de portafolio.

## Arquitectura

| Proyecto | Framework | Rol |
|---|---|---|
| `AgendaClinic.Domain` | .NET 10 | Entidades y reglas de negocio (overlap, buffers, traslado, horario laboral) |
| `AgendaClinic.Contracts` | .NET Standard 2.0 | DTOs compartidos entre la API y el cliente |
| `AgendaClinic.Application` | .NET 10 | Casos de uso e interfaces |
| `AgendaClinic.Infrastructure` | .NET 10 | EF Core + SQL Server, Ical.Net |
| `AgendaClinic.Api` | .NET 10 | ASP.NET Core Web API, SignalR, OpenAPI |
| `AgendaClinic.WinForms` | .NET Framework 4.8 | Cliente de escritorio (se abre en Visual Studio 2019) |

El motivo de combinar .NET Framework 4.8 y .NET 10 está explicado en [docs/decisions.md](docs/decisions.md) (ADR-001).

## Requisitos

- SDK de .NET 10
- SQL Server LocalDB
- Visual Studio 2019 o posterior para el cliente (`AgendaClinic.Desktop.sln`), y Visual Studio 2022 o posterior para la solución completa (`AgendaClinic.sln`)

## Compilar y probar

```powershell
dotnet build AgendaClinic.sln
dotnet test AgendaClinic.sln
```

*Las instrucciones completas de ejecución, las capturas y los diagramas se agregan en la fase F6 (ver [docs/plan.md](docs/plan.md)).*
