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

## ADR-003 — Reglas de tiempo del dominio
- **Fecha:** 2026-12-01
- **Decisión:**
  - Las fechas se guardan como hora local de las clínicas (`DateTime` sin zona, America/Bogota). Todas las sedes están en la misma zona y el cliente net48 no tiene `DateOnly` ni `TimeOnly`. El "ahora" se inyecta (`TimeProvider` en la API) para que las pruebas sean deterministas.
  - Los intervalos son semiabiertos `[Start, End)`: una cita de 9:00 a 10:00 y otra de 10:00 a 11:00 no chocan.
  - El buffer forma parte del tiempo ocupado (`End + BufferAfter`). El traslado entre sedes se suma **después** del buffer.
  - Solo el procedimiento, sin el buffer, tiene que caber dentro de la jornada laboral.
  - Si no hay un tiempo de traslado configurado entre dos sedes, se toma como 0 y se documenta en los datos semilla. Si hay duplicados, se usa el mayor.
  - `Appointment.BufferAfterMinutes` se copia del procedimiento al reservar, para que editar el catálogo no mueva las citas existentes.
  - Los mensajes de las violaciones están en español porque se muestran al usuario; los códigos (`ViolationCode`) están en inglés.

## ADR-004 — FluentAssertions 7.x
- **Fecha:** 2026-12-01
- **Decisión:** se fija FluentAssertions en 7.2.0 (licencia Apache 2.0). La versión 8 requiere una licencia comercial de Xceed.
