# Registro de decisiones (ADR cortos)

## ADR-001 — Cliente WinForms en .NET Framework 4.8 y API en .NET 10
- **Fecha:** 2026-12-01
- **Contexto:** la actividad 7.2 exige Visual Studio 2019, que no abre proyectos de .NET 6 o posteriores. Además, .NET 8 y .NET 9 quedaron sin soporte el 2026-11-10.
- **Decisión:** el cliente WinForms va en `net48` con `LangVersion 9.0`; los DTOs compartidos van en `AgendaClinic.Contracts` (`netstandard2.0`); el resto de la solución va en `net10.0` (LTS). Se crea `AgendaClinic.Desktop.sln` para abrir el cliente en VS 2019.
- **Consecuencias:** se cumple al pie de la letra la exigencia de VS 2019 y queda un escenario realista de interoperabilidad entre versiones. El cliente no reutiliza el dominio, sino que consume la API. La migración del cliente a .NET 10 queda como trabajo futuro.

## ADR-002 — SQL Server LocalDB sin Docker
- **Fecha:** 2026-12-01
- **Contexto:** las pruebas de integración necesitan SQL Server real (`sp_getapplock`). El CI corre en `windows-latest` porque hay un proyecto WinForms.
- **Decisión:** se usa LocalDB en local, en CI y para el evaluador, y no se usan Testcontainers.
- **Consecuencias:** hay un solo motor en todos los entornos y la instalación es liviana. El workflow de CI instala o arranca LocalDB.
