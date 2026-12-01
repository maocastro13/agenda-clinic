using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AgendaClinic.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Clinics",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    ApiKeyHash = table.Column<string>(type: "nchar(64)", fixedLength: true, maxLength: 64, nullable: false),
                    Color = table.Column<string>(type: "nvarchar(7)", maxLength: 7, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Clinics", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Doctors",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    Specialty = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    PhotoUrl = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    IcsToken = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Doctors", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Procedures",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    DurationMinutes = table.Column<int>(type: "int", nullable: false),
                    BufferAfterMinutes = table.Column<int>(type: "int", nullable: false),
                    Color = table.Column<string>(type: "nvarchar(7)", maxLength: 7, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Procedures", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ClinicTravelTimes",
                columns: table => new
                {
                    FromClinicId = table.Column<int>(type: "int", nullable: false),
                    ToClinicId = table.Column<int>(type: "int", nullable: false),
                    Minutes = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClinicTravelTimes", x => new { x.FromClinicId, x.ToClinicId });
                    table.ForeignKey(
                        name: "FK_ClinicTravelTimes_Clinics_FromClinicId",
                        column: x => x.FromClinicId,
                        principalTable: "Clinics",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ClinicTravelTimes_Clinics_ToClinicId",
                        column: x => x.ToClinicId,
                        principalTable: "Clinics",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Patients",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    DocumentId = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: true),
                    ClinicId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Patients", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Patients_Clinics_ClinicId",
                        column: x => x.ClinicId,
                        principalTable: "Clinics",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DoctorClinicSchedules",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DoctorId = table.Column<int>(type: "int", nullable: false),
                    ClinicId = table.Column<int>(type: "int", nullable: false),
                    DayOfWeek = table.Column<int>(type: "int", nullable: false),
                    Start = table.Column<TimeSpan>(type: "time", nullable: false),
                    End = table.Column<TimeSpan>(type: "time", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DoctorClinicSchedules", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DoctorClinicSchedules_Clinics_ClinicId",
                        column: x => x.ClinicId,
                        principalTable: "Clinics",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DoctorClinicSchedules_Doctors_DoctorId",
                        column: x => x.DoctorId,
                        principalTable: "Doctors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ExternalBlocks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DoctorId = table.Column<int>(type: "int", nullable: false),
                    Start = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    End = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    Source = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    ExternalUid = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExternalBlocks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ExternalBlocks_Doctors_DoctorId",
                        column: x => x.DoctorId,
                        principalTable: "Doctors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ExternalCalendarLinks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DoctorId = table.Column<int>(type: "int", nullable: false),
                    ExternalClinicName = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    Mode = table.Column<int>(type: "int", nullable: false),
                    IcsUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExternalCalendarLinks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ExternalCalendarLinks_Doctors_DoctorId",
                        column: x => x.DoctorId,
                        principalTable: "Doctors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Appointments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DoctorId = table.Column<int>(type: "int", nullable: false),
                    ClinicId = table.Column<int>(type: "int", nullable: false),
                    PatientId = table.Column<int>(type: "int", nullable: false),
                    ProcedureId = table.Column<int>(type: "int", nullable: false),
                    Start = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    End = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    BufferAfterMinutes = table.Column<int>(type: "int", nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false),
                    SendReminder = table.Column<bool>(type: "bit", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Appointments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Appointments_Clinics_ClinicId",
                        column: x => x.ClinicId,
                        principalTable: "Clinics",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Appointments_Doctors_DoctorId",
                        column: x => x.DoctorId,
                        principalTable: "Doctors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Appointments_Patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Appointments_Procedures_ProcedureId",
                        column: x => x.ProcedureId,
                        principalTable: "Procedures",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AppointmentServices",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AppointmentId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppointmentServices", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AppointmentServices_Appointments_AppointmentId",
                        column: x => x.AppointmentId,
                        principalTable: "Appointments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ReplicationTasks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AppointmentId = table.Column<int>(type: "int", nullable: false),
                    TargetExternalClinic = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    Action = table.Column<int>(type: "int", nullable: false),
                    Payload = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    Done = table.Column<bool>(type: "bit", nullable: false),
                    DoneAt = table.Column<DateTime>(type: "datetime2(0)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReplicationTasks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReplicationTasks_Appointments_AppointmentId",
                        column: x => x.AppointmentId,
                        principalTable: "Appointments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Clinics",
                columns: new[] { "Id", "Address", "ApiKeyHash", "Color", "Name" },
                values: new object[,]
                {
                    { 1, "Calle 93 # 15-40, Bogotá", "fd71dd7229edef47803e675b48892104a182b5e26dae9210a2cf774f62248dd8", "#1E5AA8", "Sede Chicó" },
                    { 2, "Carrera 7 # 120-20, Bogotá", "109a242ad9e8ebada19a4fd013f91286088fbec89278f96170a2f7cb0a1c371a", "#0F766E", "Sede Usaquén" },
                    { 3, "Av. La Esperanza # 68-50, Bogotá", "625808a8120abeae76a297ce1f7b6cfe6a8e09fce0261318177380f427f10a6a", "#6D28D9", "Sede Salitre" }
                });

            migrationBuilder.InsertData(
                table: "Doctors",
                columns: new[] { "Id", "FullName", "IcsToken", "PhotoUrl", "Specialty" },
                values: new object[,]
                {
                    { 1, "Dra. Laura Pérez", "3f9a1c7e5b2d4f80a6c1e9d37b5f2a41", "doctors/1.png", "Cirugía plástica" },
                    { 2, "Dr. Andrés Rincón", "8b2e6d40c9f1a37e5d84b0f2c6a19e73", "doctors/2.png", "Dermatología estética" },
                    { 3, "Dra. Camila Torres", "c47d0a95e2b8f163a9d5c01e7f4b82d6", "doctors/3.png", "Medicina estética" },
                    { 4, "Dr. Felipe Mora", "5e81b3f7a0d62c94e7b1f58a3d09c6e2", "doctors/4.png", "Cirugía plástica" }
                });

            migrationBuilder.InsertData(
                table: "Procedures",
                columns: new[] { "Id", "BufferAfterMinutes", "Color", "DurationMinutes", "Name" },
                values: new object[,]
                {
                    { 1, 10, "#1E5AA8", 30, "Consulta de valoración" },
                    { 2, 15, "#7C3AED", 30, "Aplicación de toxina botulínica" },
                    { 3, 15, "#DB2777", 45, "Relleno con ácido hialurónico" },
                    { 4, 60, "#B91C1C", 180, "Rinoplastia" },
                    { 5, 60, "#EA580C", 150, "Liposucción" },
                    { 6, 10, "#0F766E", 20, "Control posoperatorio" }
                });

            migrationBuilder.InsertData(
                table: "ClinicTravelTimes",
                columns: new[] { "FromClinicId", "ToClinicId", "Minutes" },
                values: new object[,]
                {
                    { 1, 2, 25 },
                    { 1, 3, 40 },
                    { 2, 1, 25 },
                    { 2, 3, 50 },
                    { 3, 1, 40 },
                    { 3, 2, 50 }
                });

            migrationBuilder.InsertData(
                table: "DoctorClinicSchedules",
                columns: new[] { "Id", "ClinicId", "DayOfWeek", "DoctorId", "End", "Start" },
                values: new object[,]
                {
                    { 1, 1, 1, 1, new TimeSpan(0, 13, 0, 0, 0), new TimeSpan(0, 8, 0, 0, 0) },
                    { 2, 1, 3, 1, new TimeSpan(0, 13, 0, 0, 0), new TimeSpan(0, 8, 0, 0, 0) },
                    { 3, 1, 5, 1, new TimeSpan(0, 13, 0, 0, 0), new TimeSpan(0, 8, 0, 0, 0) },
                    { 4, 2, 1, 1, new TimeSpan(0, 18, 0, 0, 0), new TimeSpan(0, 14, 0, 0, 0) },
                    { 5, 2, 3, 1, new TimeSpan(0, 18, 0, 0, 0), new TimeSpan(0, 14, 0, 0, 0) },
                    { 6, 2, 5, 1, new TimeSpan(0, 18, 0, 0, 0), new TimeSpan(0, 14, 0, 0, 0) },
                    { 7, 2, 2, 1, new TimeSpan(0, 12, 0, 0, 0), new TimeSpan(0, 8, 0, 0, 0) },
                    { 8, 2, 4, 1, new TimeSpan(0, 12, 0, 0, 0), new TimeSpan(0, 8, 0, 0, 0) },
                    { 9, 1, 2, 2, new TimeSpan(0, 17, 0, 0, 0), new TimeSpan(0, 8, 0, 0, 0) },
                    { 10, 1, 4, 2, new TimeSpan(0, 17, 0, 0, 0), new TimeSpan(0, 8, 0, 0, 0) },
                    { 11, 3, 1, 2, new TimeSpan(0, 12, 0, 0, 0), new TimeSpan(0, 8, 0, 0, 0) },
                    { 12, 3, 3, 2, new TimeSpan(0, 12, 0, 0, 0), new TimeSpan(0, 8, 0, 0, 0) },
                    { 13, 3, 5, 2, new TimeSpan(0, 12, 0, 0, 0), new TimeSpan(0, 8, 0, 0, 0) },
                    { 14, 3, 6, 2, new TimeSpan(0, 12, 0, 0, 0), new TimeSpan(0, 8, 0, 0, 0) },
                    { 15, 2, 1, 3, new TimeSpan(0, 17, 0, 0, 0), new TimeSpan(0, 8, 0, 0, 0) },
                    { 16, 2, 2, 3, new TimeSpan(0, 17, 0, 0, 0), new TimeSpan(0, 8, 0, 0, 0) },
                    { 17, 2, 3, 3, new TimeSpan(0, 17, 0, 0, 0), new TimeSpan(0, 8, 0, 0, 0) },
                    { 18, 2, 4, 3, new TimeSpan(0, 17, 0, 0, 0), new TimeSpan(0, 8, 0, 0, 0) },
                    { 19, 2, 5, 3, new TimeSpan(0, 17, 0, 0, 0), new TimeSpan(0, 8, 0, 0, 0) },
                    { 20, 3, 1, 4, new TimeSpan(0, 18, 0, 0, 0), new TimeSpan(0, 9, 0, 0, 0) },
                    { 21, 3, 2, 4, new TimeSpan(0, 18, 0, 0, 0), new TimeSpan(0, 9, 0, 0, 0) },
                    { 22, 3, 3, 4, new TimeSpan(0, 18, 0, 0, 0), new TimeSpan(0, 9, 0, 0, 0) },
                    { 23, 3, 4, 4, new TimeSpan(0, 18, 0, 0, 0), new TimeSpan(0, 9, 0, 0, 0) },
                    { 24, 3, 5, 4, new TimeSpan(0, 18, 0, 0, 0), new TimeSpan(0, 9, 0, 0, 0) }
                });

            migrationBuilder.InsertData(
                table: "ExternalCalendarLinks",
                columns: new[] { "Id", "DoctorId", "ExternalClinicName", "IcsUrl", "Mode" },
                values: new object[,]
                {
                    { 1, 1, "Clínica Estética del Country", null, 1 },
                    { 2, 2, "Dermacenter 127", null, 0 }
                });

            migrationBuilder.InsertData(
                table: "Patients",
                columns: new[] { "Id", "ClinicId", "DocumentId", "Email", "FullName", "Phone" },
                values: new object[,]
                {
                    { 1, 1, "52418736", "maria.gomez@example.com", "María Fernanda Gómez", "3105551201" },
                    { 2, 1, "1020456789", null, "Juan Sebastián Ruiz", "3115551202" },
                    { 3, 1, "39654218", "paola.martinez@example.com", "Paola Andrea Martínez", "3125551203" },
                    { 4, 2, "79845123", null, "Carlos Eduardo Vargas", "3135551204" },
                    { 5, 2, "1032547896", "diana.ortiz@example.com", "Diana Carolina Ortiz", "3145551205" },
                    { 6, 2, "80123456", null, "Santiago Herrera Lozano", "3155551206" },
                    { 7, 3, "1015987654", "natalia.cardenas@example.com", "Natalia Cárdenas Rojas", "3165551207" },
                    { 8, 3, "74125896", null, "Andrés Felipe Salazar", "3175551208" },
                    { 9, 3, "1098765432", "luisa.castano@example.com", "Luisa Marcela Castaño", "3185551209" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Appointments_ClinicId_Start",
                table: "Appointments",
                columns: new[] { "ClinicId", "Start" });

            migrationBuilder.CreateIndex(
                name: "IX_Appointments_DoctorId_Start",
                table: "Appointments",
                columns: new[] { "DoctorId", "Start" });

            migrationBuilder.CreateIndex(
                name: "IX_Appointments_PatientId",
                table: "Appointments",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_Appointments_ProcedureId",
                table: "Appointments",
                column: "ProcedureId");

            migrationBuilder.CreateIndex(
                name: "IX_AppointmentServices_AppointmentId",
                table: "AppointmentServices",
                column: "AppointmentId");

            migrationBuilder.CreateIndex(
                name: "IX_Clinics_ApiKeyHash",
                table: "Clinics",
                column: "ApiKeyHash",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ClinicTravelTimes_ToClinicId",
                table: "ClinicTravelTimes",
                column: "ToClinicId");

            migrationBuilder.CreateIndex(
                name: "IX_DoctorClinicSchedules_ClinicId",
                table: "DoctorClinicSchedules",
                column: "ClinicId");

            migrationBuilder.CreateIndex(
                name: "IX_DoctorClinicSchedules_DoctorId_DayOfWeek",
                table: "DoctorClinicSchedules",
                columns: new[] { "DoctorId", "DayOfWeek" });

            migrationBuilder.CreateIndex(
                name: "IX_Doctors_IcsToken",
                table: "Doctors",
                column: "IcsToken",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ExternalBlocks_DoctorId_ExternalUid",
                table: "ExternalBlocks",
                columns: new[] { "DoctorId", "ExternalUid" },
                unique: true,
                filter: "[ExternalUid] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_ExternalBlocks_DoctorId_Start",
                table: "ExternalBlocks",
                columns: new[] { "DoctorId", "Start" });

            migrationBuilder.CreateIndex(
                name: "IX_ExternalCalendarLinks_DoctorId",
                table: "ExternalCalendarLinks",
                column: "DoctorId");

            migrationBuilder.CreateIndex(
                name: "IX_Patients_ClinicId_DocumentId",
                table: "Patients",
                columns: new[] { "ClinicId", "DocumentId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ReplicationTasks_AppointmentId",
                table: "ReplicationTasks",
                column: "AppointmentId");

            migrationBuilder.CreateIndex(
                name: "IX_ReplicationTasks_Done_CreatedAt",
                table: "ReplicationTasks",
                columns: new[] { "Done", "CreatedAt" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AppointmentServices");

            migrationBuilder.DropTable(
                name: "ClinicTravelTimes");

            migrationBuilder.DropTable(
                name: "DoctorClinicSchedules");

            migrationBuilder.DropTable(
                name: "ExternalBlocks");

            migrationBuilder.DropTable(
                name: "ExternalCalendarLinks");

            migrationBuilder.DropTable(
                name: "ReplicationTasks");

            migrationBuilder.DropTable(
                name: "Appointments");

            migrationBuilder.DropTable(
                name: "Doctors");

            migrationBuilder.DropTable(
                name: "Patients");

            migrationBuilder.DropTable(
                name: "Procedures");

            migrationBuilder.DropTable(
                name: "Clinics");
        }
    }
}
