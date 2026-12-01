using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ProyectoLuisRebazaNeira.Migrations
{
    /// <inheritdoc />
    public partial class PrimeraMigracionEIntracionDeModelos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Carreras",
                columns: table => new
                {
                    IdCarrera = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NombreCarrera = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DescripcionCarrera = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Activa = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Carreras", x => x.IdCarrera);
                });

            migrationBuilder.CreateTable(
                name: "Roles",
                columns: table => new
                {
                    IdRol = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NombreRol = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roles", x => x.IdRol);
                });

            migrationBuilder.CreateTable(
                name: "TiposCita",
                columns: table => new
                {
                    IdTipoCita = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    DuracionMinutos = table.Column<int>(type: "int", nullable: false),
                    PermitePresencial = table.Column<bool>(type: "bit", nullable: false),
                    PermiteVirtual = table.Column<bool>(type: "bit", nullable: false),
                    Activo = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TiposCita", x => x.IdTipoCita);
                    table.CheckConstraint("CK_TipoCita_Duracion", "[DuracionMinutos] BETWEEN 1 AND 1440");
                    table.CheckConstraint("CK_TipoCita_Modalidad", "[PermitePresencial] = 1 OR [PermiteVirtual] = 1");
                });

            migrationBuilder.CreateTable(
                name: "Usuarios",
                columns: table => new
                {
                    IdUsuario = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombres = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Apellidos = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Correo = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Telefono = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Activo = table.Column<bool>(type: "bit", nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IdRol = table.Column<int>(type: "int", nullable: false),
                    IdCarrera = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Usuarios", x => x.IdUsuario);
                    table.ForeignKey(
                        name: "FK_Usuarios_Carreras_IdCarrera",
                        column: x => x.IdCarrera,
                        principalTable: "Carreras",
                        principalColumn: "IdCarrera",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Usuarios_Roles_IdRol",
                        column: x => x.IdRol,
                        principalTable: "Roles",
                        principalColumn: "IdRol",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Consultas",
                columns: table => new
                {
                    IdConsulta = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Asunto = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    NombreContacto = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CorreoContacto = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    TelefonoContacto = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    FechaRegistro = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Estado = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    IdUsuario = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Consultas", x => x.IdConsulta);
                    table.ForeignKey(
                        name: "FK_Consultas_Usuarios_IdUsuario",
                        column: x => x.IdUsuario,
                        principalTable: "Usuarios",
                        principalColumn: "IdUsuario",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "HorariosAtencion",
                columns: table => new
                {
                    IdHorario = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdUsuario = table.Column<int>(type: "int", nullable: false),
                    DiaSemana = table.Column<int>(type: "int", nullable: false),
                    HoraInicio = table.Column<TimeOnly>(type: "time", nullable: false),
                    HoraFin = table.Column<TimeOnly>(type: "time", nullable: false),
                    ModalidadDisponible = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Activo = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HorariosAtencion", x => x.IdHorario);
                    table.CheckConstraint("CK_HorarioAtencion_DiaSemana", "[DiaSemana] BETWEEN 0 AND 6");
                    table.CheckConstraint("CK_HorarioAtencion_Horas", "[HoraInicio] < [HoraFin]");
                    table.CheckConstraint("CK_HorarioAtencion_Modalidad", "[ModalidadDisponible] IN ('Presencial', 'Virtual', 'Ambas')");
                    table.ForeignKey(
                        name: "FK_HorariosAtencion_Usuarios_IdUsuario",
                        column: x => x.IdUsuario,
                        principalTable: "Usuarios",
                        principalColumn: "IdUsuario",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SolicitudesAcademicas",
                columns: table => new
                {
                    IdSolicitud = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TipoSolicitud = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    FechaRegistro = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Estado = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    IdUsuario = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SolicitudesAcademicas", x => x.IdSolicitud);
                    table.ForeignKey(
                        name: "FK_SolicitudesAcademicas_Usuarios_IdUsuario",
                        column: x => x.IdUsuario,
                        principalTable: "Usuarios",
                        principalColumn: "IdUsuario",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RespuestasConsultas",
                columns: table => new
                {
                    IdRespuesta = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Contenido = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    FechaRespuesta = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IdConsulta = table.Column<int>(type: "int", nullable: false),
                    IdUsuario = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RespuestasConsultas", x => x.IdRespuesta);
                    table.ForeignKey(
                        name: "FK_RespuestasConsultas_Consultas_IdConsulta",
                        column: x => x.IdConsulta,
                        principalTable: "Consultas",
                        principalColumn: "IdConsulta",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RespuestasConsultas_Usuarios_IdUsuario",
                        column: x => x.IdUsuario,
                        principalTable: "Usuarios",
                        principalColumn: "IdUsuario",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Citas",
                columns: table => new
                {
                    IdCita = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CodigoSeguimiento = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    IdTipoCita = table.Column<int>(type: "int", nullable: false),
                    IdHorario = table.Column<int>(type: "int", nullable: false),
                    IdUsuario = table.Column<int>(type: "int", nullable: true),
                    NombreContacto = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CorreoContacto = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    TelefonoContacto = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Motivo = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    Modalidad = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    FechaHoraProgramada = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DuracionMinutos = table.Column<int>(type: "int", nullable: false),
                    Estado = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    EnlaceVirtual = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    FechaRegistro = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Citas", x => x.IdCita);
                    table.CheckConstraint("CK_Cita_Duracion", "[DuracionMinutos] BETWEEN 1 AND 1440");
                    table.CheckConstraint("CK_Cita_Estado", "[Estado] IN ('Confirmada', 'Atendida', 'Cancelada')");
                    table.CheckConstraint("CK_Cita_Modalidad", "[Modalidad] IN ('Presencial', 'Virtual')");
                    table.ForeignKey(
                        name: "FK_Citas_HorariosAtencion_IdHorario",
                        column: x => x.IdHorario,
                        principalTable: "HorariosAtencion",
                        principalColumn: "IdHorario",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Citas_TiposCita_IdTipoCita",
                        column: x => x.IdTipoCita,
                        principalTable: "TiposCita",
                        principalColumn: "IdTipoCita",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Citas_Usuarios_IdUsuario",
                        column: x => x.IdUsuario,
                        principalTable: "Usuarios",
                        principalColumn: "IdUsuario",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DocumentosSolicitudes",
                columns: table => new
                {
                    IdDocumento = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NombreOriginal = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    RutaAlmacenamiento = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    TipoMime = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    TamanoBytes = table.Column<long>(type: "bigint", nullable: false),
                    FechaSubida = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IdSolicitud = table.Column<int>(type: "int", nullable: false),
                    IdUsuario = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DocumentosSolicitudes", x => x.IdDocumento);
                    table.ForeignKey(
                        name: "FK_DocumentosSolicitudes_SolicitudesAcademicas_IdSolicitud",
                        column: x => x.IdSolicitud,
                        principalTable: "SolicitudesAcademicas",
                        principalColumn: "IdSolicitud",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DocumentosSolicitudes_Usuarios_IdUsuario",
                        column: x => x.IdUsuario,
                        principalTable: "Usuarios",
                        principalColumn: "IdUsuario",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "HistorialSolicitudes",
                columns: table => new
                {
                    IdHistorial = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EstadoAnterior = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    EstadoNuevo = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    FechaCambio = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Observacion = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IdSolicitud = table.Column<int>(type: "int", nullable: false),
                    IdUsuario = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HistorialSolicitudes", x => x.IdHistorial);
                    table.ForeignKey(
                        name: "FK_HistorialSolicitudes_SolicitudesAcademicas_IdSolicitud",
                        column: x => x.IdSolicitud,
                        principalTable: "SolicitudesAcademicas",
                        principalColumn: "IdSolicitud",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HistorialSolicitudes_Usuarios_IdUsuario",
                        column: x => x.IdUsuario,
                        principalTable: "Usuarios",
                        principalColumn: "IdUsuario",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "HistorialCitas",
                columns: table => new
                {
                    IdHistorialCita = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdCita = table.Column<int>(type: "int", nullable: false),
                    EstadoAnterior = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    EstadoNuevo = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    FechaHoraAnterior = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FechaHoraNueva = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModalidadAnterior = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    ModalidadNueva = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    DuracionAnterior = table.Column<int>(type: "int", nullable: true),
                    DuracionNueva = table.Column<int>(type: "int", nullable: true),
                    IdHorarioAnterior = table.Column<int>(type: "int", nullable: true),
                    IdHorarioNuevo = table.Column<int>(type: "int", nullable: true),
                    FechaCambio = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Observacion = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    OrigenCambio = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    IdUsuario = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HistorialCitas", x => x.IdHistorialCita);
                    table.ForeignKey(
                        name: "FK_HistorialCitas_Citas_IdCita",
                        column: x => x.IdCita,
                        principalTable: "Citas",
                        principalColumn: "IdCita",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HistorialCitas_HorariosAtencion_IdHorarioAnterior",
                        column: x => x.IdHorarioAnterior,
                        principalTable: "HorariosAtencion",
                        principalColumn: "IdHorario",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HistorialCitas_HorariosAtencion_IdHorarioNuevo",
                        column: x => x.IdHorarioNuevo,
                        principalTable: "HorariosAtencion",
                        principalColumn: "IdHorario",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HistorialCitas_Usuarios_IdUsuario",
                        column: x => x.IdUsuario,
                        principalTable: "Usuarios",
                        principalColumn: "IdUsuario",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Roles",
                columns: new[] { "IdRol", "Descripcion", "NombreRol" },
                values: new object[,]
                {
                    { 1, "Administra y configura el sistema.", "Administrador" },
                    { 2, "Gestiona consultas, solicitudes y citas.", "Personal Administrativo" },
                    { 3, "Usuario interesado en ingresar al instituto.", "Postulante" },
                    { 4, "Usuario que pertenece al instituto.", "Estudiante" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Carreras_NombreCarrera",
                table: "Carreras",
                column: "NombreCarrera",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Citas_CodigoSeguimiento",
                table: "Citas",
                column: "CodigoSeguimiento",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Citas_IdHorario",
                table: "Citas",
                column: "IdHorario");

            migrationBuilder.CreateIndex(
                name: "IX_Citas_IdTipoCita",
                table: "Citas",
                column: "IdTipoCita");

            migrationBuilder.CreateIndex(
                name: "IX_Citas_IdUsuario",
                table: "Citas",
                column: "IdUsuario");

            migrationBuilder.CreateIndex(
                name: "IX_Consultas_IdUsuario",
                table: "Consultas",
                column: "IdUsuario");

            migrationBuilder.CreateIndex(
                name: "IX_DocumentosSolicitudes_IdSolicitud",
                table: "DocumentosSolicitudes",
                column: "IdSolicitud");

            migrationBuilder.CreateIndex(
                name: "IX_DocumentosSolicitudes_IdUsuario",
                table: "DocumentosSolicitudes",
                column: "IdUsuario");

            migrationBuilder.CreateIndex(
                name: "IX_HistorialCitas_IdCita",
                table: "HistorialCitas",
                column: "IdCita");

            migrationBuilder.CreateIndex(
                name: "IX_HistorialCitas_IdHorarioAnterior",
                table: "HistorialCitas",
                column: "IdHorarioAnterior");

            migrationBuilder.CreateIndex(
                name: "IX_HistorialCitas_IdHorarioNuevo",
                table: "HistorialCitas",
                column: "IdHorarioNuevo");

            migrationBuilder.CreateIndex(
                name: "IX_HistorialCitas_IdUsuario",
                table: "HistorialCitas",
                column: "IdUsuario");

            migrationBuilder.CreateIndex(
                name: "IX_HistorialSolicitudes_IdSolicitud",
                table: "HistorialSolicitudes",
                column: "IdSolicitud");

            migrationBuilder.CreateIndex(
                name: "IX_HistorialSolicitudes_IdUsuario",
                table: "HistorialSolicitudes",
                column: "IdUsuario");

            migrationBuilder.CreateIndex(
                name: "IX_HorariosAtencion_IdUsuario",
                table: "HorariosAtencion",
                column: "IdUsuario");

            migrationBuilder.CreateIndex(
                name: "IX_RespuestasConsultas_IdConsulta",
                table: "RespuestasConsultas",
                column: "IdConsulta");

            migrationBuilder.CreateIndex(
                name: "IX_RespuestasConsultas_IdUsuario",
                table: "RespuestasConsultas",
                column: "IdUsuario");

            migrationBuilder.CreateIndex(
                name: "IX_Roles_NombreRol",
                table: "Roles",
                column: "NombreRol",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SolicitudesAcademicas_IdUsuario",
                table: "SolicitudesAcademicas",
                column: "IdUsuario");

            migrationBuilder.CreateIndex(
                name: "IX_TiposCita_Nombre",
                table: "TiposCita",
                column: "Nombre",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Usuarios_Correo",
                table: "Usuarios",
                column: "Correo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Usuarios_IdCarrera",
                table: "Usuarios",
                column: "IdCarrera");

            migrationBuilder.CreateIndex(
                name: "IX_Usuarios_IdRol",
                table: "Usuarios",
                column: "IdRol");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DocumentosSolicitudes");

            migrationBuilder.DropTable(
                name: "HistorialCitas");

            migrationBuilder.DropTable(
                name: "HistorialSolicitudes");

            migrationBuilder.DropTable(
                name: "RespuestasConsultas");

            migrationBuilder.DropTable(
                name: "Citas");

            migrationBuilder.DropTable(
                name: "SolicitudesAcademicas");

            migrationBuilder.DropTable(
                name: "Consultas");

            migrationBuilder.DropTable(
                name: "HorariosAtencion");

            migrationBuilder.DropTable(
                name: "TiposCita");

            migrationBuilder.DropTable(
                name: "Usuarios");

            migrationBuilder.DropTable(
                name: "Carreras");

            migrationBuilder.DropTable(
                name: "Roles");
        }
    }
}
