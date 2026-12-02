# Notas para la declaración de diseño

> La actividad 7.2 pide que **tú** escribas la declaración de diseño **con tus propias palabras**, en un párrafo aproximadamente, de forma informal y única para esta actividad. Este archivo **no es la declaración**: es solo un registro de hechos del proceso para que no se te olvide nada al escribirla. No lo copies tal cual.

## Hechos del proceso (para elegir los que quieras mencionar)

**Origen de la idea**
- El problema lo validaste hablando con una recepcionista de una clínica de cirugía estética: sedes desincronizadas y médicos que trabajan en varias clínicas con sistemas distintos, lo que causa overbooking.
- Incorporaste el feedback del foro 5.1 de tu compañero Piter Velásquez: validar intervalos completos y no solo la hora de inicio, tener en cuenta los buffers y los traslados entre sedes, y manejar la concurrencia.

**Herramientas**
- Claude Code (Anthropic) como asistente de programación. Usaste el modelo Opus como "orquestador" (arquitectura, reglas críticas, revisión) y delegaste en Sonnet la construcción de los formularios WinForms a partir de especificaciones. Tú definiste el problema, las reglas de negocio, las prioridades y las decisiones, y revisaste el resultado.
- Visual Studio 2022/2026 Community y la CLI de .NET. El cliente se hizo en .NET Framework 4.8 para que también abra en Visual Studio 2019, como pide la actividad.
- SQL Server LocalDB (base de datos), Entity Framework Core (acceso a datos), xUnit + FluentAssertions (pruebas), SignalR (tiempo real), Ical.Net (calendarios .ics), GitHub y GitHub Actions (repositorio y compilación automática).

**Proceso**
- Primero escribiste el contexto del proyecto (`CLAUDE.md`) y un plan por fases con fecha límite (`docs/plan.md`).
- Las reglas de negocio se programaron primero con pruebas (TDD): por ejemplo, la prueba de que una cita de 9:00 a 10:00 choca con otra de 9:30 a 10:30.
- Las decisiones importantes quedaron registradas en `docs/decisions.md`, por ejemplo la de usar .NET Framework 4.8 en el cliente (VS 2019) y .NET 10 en la API.
- Al final de cada fase se compiló, se corrieron todas las pruebas y se hizo commit en GitHub.

**Requisitos del curso cubiertos**
- Al menos 3 formularios: se hicieron 6 (principal, cita, disponibilidad, paciente, cola de replicación e importación .ics).
- Decisiones, ciclos, arreglos, métodos y todos los controles de la semana 7.
- Paso 2 opcional (base de datos): SQL Server con tablas, migraciones y datos de demostración. La aplicación guarda y consulta datos.

## Preguntas que te pueden ayudar a escribirla
- ¿Qué parte hiciste tú directamente y qué parte le pediste a la IA?
- ¿Qué tuviste que corregir o decidir tú cuando la IA propuso algo?
- ¿Qué aprendiste que no sabías antes (por ejemplo, la concurrencia o los archivos .ics)?
