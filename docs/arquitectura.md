# Arquitectura de AgendaClinic

## Vista general

```mermaid
flowchart LR
    subgraph Sedes["Sedes de la red (cliente de escritorio)"]
        W1["WinForms<br/>Sede Chicó"]
        W2["WinForms<br/>Sede Usaquén"]
        W3["WinForms<br/>Sede Salitre"]
    end

    subgraph Api["AgendaClinic.Api (ASP.NET Core, .NET 10)"]
        REST["Controladores REST<br/>X-Clinic-Key"]
        HUB["SignalR Hub<br/>/hubs/agenda"]
        FEED["Feed busy.ics<br/>(token del médico)"]
    end

    APP["Application<br/>BookingService · AgendaQueryService<br/>FederationService"]
    DOM["Domain<br/>SchedulingPolicy · AvailabilityCalculator"]
    INF["Infrastructure<br/>EF Core · sp_getapplock · Ical.Net"]
    DB[("SQL Server<br/>LocalDB / Azure SQL")]

    EXT["Otras clínicas<br/>Google / Outlook"]

    W1 & W2 & W3 -- "HTTP JSON" --> REST
    HUB -- "AgendaChanged" --> W1 & W2 & W3
    REST --> APP --> DOM
    APP --> INF --> DB
    APP -. "notifica" .-> HUB
    FEED --> APP
    EXT -- "suscripción .ics" --> FEED
    EXT -- "archivo / URL .ics<br/>(lo descarga el cliente)" --> W1
```

| Capa | Proyecto | Framework | Responsabilidad |
|---|---|---|---|
| Dominio | `AgendaClinic.Domain` | .NET 10 | Entidades y reglas puras: overlap por intervalos, buffers, traslado entre sedes, jornada laboral, bloques externos y cálculo de disponibilidad. No depende de nada. |
| Contratos | `AgendaClinic.Contracts` | .NET Standard 2.0 | DTOs y nombres de eventos compartidos por la API (.NET 10) y el cliente (.NET Framework 4.8). |
| Aplicación | `AgendaClinic.Application` | .NET 10 | Casos de uso (reservar, mover, cancelar, consultar, federar) e interfaces (`IAgendaDbContext`, `IDoctorScheduleLock`, `ICalendarCodec`, `IAgendaNotifier`). |
| Infraestructura | `AgendaClinic.Infrastructure` | .NET 10 | EF Core + SQL Server, migraciones, datos semilla, bloqueo por médico con `sp_getapplock` e iCalendar con Ical.Net. |
| API | `AgendaClinic.Api` | .NET 10 | REST, autenticación por clave de sede, hub de SignalR y OpenAPI/Swagger. |
| Cliente | `AgendaClinic.WinForms` | .NET Framework 4.8 | Interfaz de escritorio. Solo consume la API: no contiene reglas de negocio. |

## Reserva segura ante concurrencia

Dos sedes intentan reservar al mismo médico en el mismo horario. El bloqueo es **por médico** (no por sede), así que también cubre los choques entre clínicas distintas.

```mermaid
sequenceDiagram
    autonumber
    participant A as Sede Chicó
    participant B as Sede Usaquén
    participant API as API (BookingService)
    participant SQL as SQL Server

    par Reserva simultánea
        A->>API: POST /api/appointments (Dr. Rincón 10:00)
    and
        B->>API: POST /api/appointments (Dr. Rincón 10:00)
    end
    API->>SQL: BEGIN TRAN + sp_getapplock 'doctor:2' (A)
    API->>SQL: BEGIN TRAN + sp_getapplock 'doctor:2' (B) — espera
    API->>SQL: Releer agenda, validar e INSERT (A)
    API->>SQL: COMMIT (A) — libera el bloqueo
    API-->>A: 201 Created
    API->>SQL: Releer agenda (B) — ya ve la cita de A
    API->>SQL: ROLLBACK (B)
    API-->>B: 409 Conflict + nextAvailableStart
    API--)A: SignalR AgendaChanged
    API--)B: SignalR AgendaChanged
```

## Modelo de datos (ERD)

```mermaid
erDiagram
    Clinic ||--o{ DoctorClinicSchedule : "tiene jornadas"
    Doctor ||--o{ DoctorClinicSchedule : "trabaja en"
    Clinic ||--o{ ClinicTravelTime : "origen"
    Clinic ||--o{ ClinicTravelTime : "destino"
    Clinic ||--o{ Patient : "registra"
    Clinic ||--o{ Appointment : "agenda"
    Doctor ||--o{ Appointment : "atiende"
    Patient ||--o{ Appointment : "asiste"
    Procedure ||--o{ Appointment : "define duración"
    Appointment ||--o{ AppointmentService : "servicios adicionales"
    Appointment ||--o{ ReplicationTask : "genera"
    Doctor ||--o{ ExternalBlock : "bloqueos importados"
    Doctor ||--o{ ExternalCalendarLink : "clínicas externas"

    Clinic {
        int Id PK
        string Name
        string Address
        string ApiKeyHash "SHA-256"
        string Color
    }
    Doctor {
        int Id PK
        string FullName
        string Specialty
        string PhotoUrl
        string IcsToken
    }
    DoctorClinicSchedule {
        int Id PK
        int DoctorId FK
        int ClinicId FK
        int DayOfWeek
        time Start
        time End
    }
    ClinicTravelTime {
        int FromClinicId PK
        int ToClinicId PK
        int Minutes
    }
    Patient {
        int Id PK
        int ClinicId FK
        string FullName
        string DocumentId
        string Phone
        string Email
    }
    Procedure {
        int Id PK
        string Name
        int DurationMinutes
        int BufferAfterMinutes
        string Color
    }
    Appointment {
        int Id PK
        int DoctorId FK
        int ClinicId FK
        int PatientId FK
        int ProcedureId FK
        datetime Start
        datetime End
        int BufferAfterMinutes
        string Type "InPerson | Virtual"
        bool SendReminder
        string Status "Booked | Cancelled | Fulfilled"
        rowversion RowVersion
    }
    AppointmentService {
        int Id PK
        int AppointmentId FK
        string Name
    }
    ExternalBlock {
        int Id PK
        int DoctorId FK
        datetime Start
        datetime End
        string Source
        string ExternalUid
    }
    ExternalCalendarLink {
        int Id PK
        int DoctorId FK
        string ExternalClinicName
        string Mode "Ics | Manual"
        string IcsUrl
    }
    ReplicationTask {
        int Id PK
        int AppointmentId FK
        string TargetExternalClinic
        string Action "Create | Move | Cancel"
        string Payload
        datetime CreatedAt
        bool Done
        datetime DoneAt
    }
```

## Reglas de negocio implementadas

| Regla | Dónde | Pruebas |
|---|---|---|
| Overlap por intervalos `A.Start < B.End && B.Start < A.End` (9:00–10:00 contra 9:30–10:30 choca) | `Domain/Scheduling/SchedulingPolicy` | `Domain.Tests`, `AppointmentTests.NineToTen_Versus_NineThirty…` |
| Buffer `End + BufferAfter` | `Domain` (`OccupiedEnd`) | `Domain.Tests` |
| Traslado entre sedes (`ClinicTravelTime`) | `SchedulingPolicy` | `Domain.Tests` |
| Jornada laboral por sede, fechas pasadas y bloques externos | `SchedulingPolicy` | `Domain.Tests`, `FederationTests` |
| Concurrencia: exactamente una de dos reservas simultáneas gana | `BookingService` + `SqlDoctorScheduleLock` | `AppointmentTests` (5 rondas) |
| 409 con el siguiente horario libre | `AvailabilityCalculator.FindNextAvailable` | `AppointmentTests` |
| Privacidad: otras sedes solo ven "Ocupado – otra sede" | `AgendaQueryService` | `AppointmentTests` |
| Tiempo real | `AgendaHub` + `SignalRAgendaNotifier` | `AgendaHubTests` |
| Feed e importación `.ics`, cola de replicación | `FederationService` + `IcalNetCalendarCodec` | `FederationTests` |

## Trabajo futuro: HL7 FHIR R4

El modelo ya usa nombres compatibles con FHIR, así que una fachada FHIR se podría montar sobre los mismos casos de uso:

| AgendaClinic | Recurso FHIR R4 |
|---|---|
| `Doctor` | `Practitioner` |
| `Clinic` | `Location` / `Organization` |
| `DoctorClinicSchedule` | `Schedule` (+ `PractitionerRole`) |
| Horarios libres de `availability` | `Slot` (`status = free`) |
| `BusyBlock`, `ExternalBlock` | `Slot` (`status = busy`) |
| `Appointment` | `Appointment` |
| `Patient` | `Patient` |
| `Procedure` | `HealthcareService` / `ActivityDefinition` |

El paso natural sería exponer `GET /fhir/Slot?schedule=…&start=…` y `POST /fhir/Appointment`, reutilizando `BookingService` para no duplicar las reglas.
