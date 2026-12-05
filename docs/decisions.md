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

## ADR-005 — Reserva segura ante concurrencia
- **Fecha:** 2026-12-01
- **Decisión:** `BookingService` abre una transacción `READ COMMITTED` y toma `sp_getapplock` exclusivo con la clave `doctor:{id}` (`@LockOwner = 'Transaction'`, timeout de 10 s) **antes** de releer la agenda y validar. El insert y la cola de replicación se confirman en la misma transacción. El bloqueo se libera con el commit o el rollback.
- **Por qué no `SERIALIZABLE`:** el bloqueo por médico es explícito, no produce deadlocks por rangos de clave y también cubre los cruces entre sedes, porque el recurso es el médico y no la clínica.
- **Verificación:** la prueba de integración lanza 5 rondas de dos reservas simultáneas del mismo horario; en cada ronda hay exactamente una respuesta 201 y una 409.

## ADR-006 — Contrato HTTP de la API
- **Fecha:** 2026-12-01
- **Decisión:**
  - Autenticación: un esquema propio `ClinicKey`, con política de autorización por defecto, de modo que todo endpoint exige clave salvo `/openapi` y `/swagger`. En la base solo se guarda el SHA-256 de la clave. Las claves `*-dev-key` son de demostración.
  - **Toda** violación de agenda (incluidas la fecha pasada y el horario fuera de jornada) responde **409** con `ScheduleConflictResponse` (violaciones y `nextAvailableStart`), así el cliente maneja un solo caso. Los datos inválidos (paciente inexistente, campos obligatorios) responden 400 `ValidationProblem`. Lo que no existe o pertenece a otra sede responde 404, para no revelar su existencia.
  - Cancelar es un `DELETE` lógico (`Status = Cancelled`).
  - Los enums viajan como texto (`JsonStringEnumConverter`).
  - Se usa OpenAPI nativo de .NET 10 (`/openapi/v1.json`) con Swagger UI (`/swagger`).
  - La zona horaria es configurable (`Clinic:TimeZone`, por defecto `America/Bogota`), así la API puede correr en servidores con hora UTC (Azure).

## ADR-007 — Entorno de desarrollo sin VS 2019
- **Fecha:** 2026-12-01
- **Contexto:** el autor no tiene VS 2019, y Microsoft ya no lo ofrece para descarga gratuita.
- **Decisión:** se mantiene ADR-001. El desarrollo se hace con VS 2022/2026 y con el CLI de .NET 10. Los proyectos `net48` de estilo SDK se abren con el Designer en VS 2019, 2022 y 2026, así que `AgendaClinic.Desktop.sln` sigue siendo la solución que puede abrir el evaluador en VS 2019. La solución completa (API en .NET 10) requiere VS 2026 o el CLI.

## ADR-008 — Tiempo real con SignalR
- **Fecha:** 2026-12-01
- **Decisión:** el hub `/hubs/agenda` usa la misma autenticación `X-Clinic-Key` que la API. Cada conexión entra al grupo `clinic:{id}` y se suscribe a `doctor:{id}`. `SignalRAgendaNotifier` reemplaza al notificador nulo y publica `AgendaChanged` en el grupo del médico y en el de la clínica que hizo el cambio.
- **Privacidad:** el evento no lleva datos del paciente, así que cualquier sede puede suscribirse a cualquier médico. El cliente vuelve a pedir la agenda, y la API aplica el filtro de privacidad.
- **Robustez:** si la notificación falla, la reserva no falla (solo queda un log). El cliente tiene un `Timer` de polling como respaldo.

## ADR-009 — Agenda federada (.ics)
- **Fecha:** 2026-12-01
- **Decisión:**
  - El feed `GET /api/doctors/{id}/busy.ics?token=` es anónimo pero está protegido por el token del médico (comparación en tiempo constante). Cubre de −30 a +180 días, solo incluye citas de AgendaClinic con el texto "Ocupado" y las horas en UTC. **No reexporta** los `ExternalBlocks`, para evitar ecos entre sistemas.
  - El enlace al feed (`DoctorDto.BusyFeedPath`) solo se envía a las sedes donde trabaja el médico.
  - La importación recibe el **texto** del `.ics`. Si la fuente es una URL, la descarga el cliente y no el servidor, para evitar SSRF. Al reimportar la misma fuente se reemplazan sus bloques. Se expanden las recurrencias y se omiten los eventos cancelados o transparentes (libres). Límite: 2 MB.
  - La importación no toma el bloqueo del médico: es un proceso periódico, y una reserva concurrente se resuelve en la siguiente validación.
  - La cola de replicación muestra las tareas de las citas de la sede que llama. Marcarlas como hechas guarda `DoneAt`.

## ADR-010 — Arranque local sin pasos manuales
- **Fecha:** 2026-12-05
- **Contexto:** al probar el proyecto, el arranque fallaba si LocalDB había olvidado la base de datos (error 5170, los archivos `.mdf` seguían en disco), si se ejecutaba solo el cliente sin la API o si Visual Studio iniciaba un proyecto de biblioteca.
- **Decisión:**
  - `INICIAR.bat` (doble clic) compila, arranca la API y abre dos clientes.
  - Si el cliente no encuentra la API en `localhost`, ofrece arrancarla desde el código fuente (requiere el SDK de .NET 10).
  - Si LocalDB ya no registra la base pero sus archivos existen, la API los vuelve a adjuntar en lugar de fallar. No borra datos.
  - La API siempre usa `http://localhost:5138`, carga datos de demostración y repone citas cuando todas quedaron en el pasado (`SeedDemoData`).
  - El cliente es el primer proyecto de `AgendaClinic.sln`, así Visual Studio no elige una biblioteca como inicio.
