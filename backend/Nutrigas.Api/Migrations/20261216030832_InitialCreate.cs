using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Nutrigas.Api.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "colaboradores",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    dni = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    nombre_completo = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    carrera = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    estado = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    fecha_inscripcion = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_colaboradores", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "turnos",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    fecha = table.Column<DateOnly>(type: "date", nullable: false),
                    horario = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    cupo_minimo = table.Column<int>(type: "integer", nullable: false),
                    cupo_maximo = table.Column<int>(type: "integer", nullable: false),
                    estado = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    motivo_estado = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_turnos", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "usuarios_admin",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    nombre = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    email = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    password_hash = table.Column<string>(type: "text", nullable: false),
                    rol = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    activo = table.Column<bool>(type: "boolean", nullable: false),
                    fecha_creacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_usuarios_admin", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "planillas_biodigestor",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    turno_id = table.Column<int>(type: "integer", nullable: false),
                    colaborador_id = table.Column<int>(type: "integer", nullable: false),
                    kilos_residuos = table.Column<decimal>(type: "numeric(10,2)", nullable: false),
                    litros_biol = table.Column<decimal>(type: "numeric(10,2)", nullable: false),
                    ph = table.Column<decimal>(type: "numeric(4,2)", nullable: false),
                    temperatura = table.Column<decimal>(type: "numeric(5,2)", nullable: false),
                    observaciones = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    fecha_carga = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_planillas_biodigestor", x => x.id);
                    table.ForeignKey(
                        name: "FK_planillas_biodigestor_colaboradores_colaborador_id",
                        column: x => x.colaborador_id,
                        principalTable: "colaboradores",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_planillas_biodigestor_turnos_turno_id",
                        column: x => x.turno_id,
                        principalTable: "turnos",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "registro_actividad",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    colaborador_id = table.Column<int>(type: "integer", nullable: false),
                    turno_id = table.Column<int>(type: "integer", nullable: false),
                    asistio = table.Column<bool>(type: "boolean", nullable: false),
                    horas_registradas = table.Column<decimal>(type: "numeric(5,2)", nullable: false),
                    fecha = table.Column<DateOnly>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_registro_actividad", x => x.id);
                    table.ForeignKey(
                        name: "FK_registro_actividad_colaboradores_colaborador_id",
                        column: x => x.colaborador_id,
                        principalTable: "colaboradores",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_registro_actividad_turnos_turno_id",
                        column: x => x.turno_id,
                        principalTable: "turnos",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "turno_colaboradores",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    turno_id = table.Column<int>(type: "integer", nullable: false),
                    colaborador_id = table.Column<int>(type: "integer", nullable: false),
                    fecha_reserva = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    estado = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_turno_colaboradores", x => x.id);
                    table.ForeignKey(
                        name: "FK_turno_colaboradores_colaboradores_colaborador_id",
                        column: x => x.colaborador_id,
                        principalTable: "colaboradores",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_turno_colaboradores_turnos_turno_id",
                        column: x => x.turno_id,
                        principalTable: "turnos",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "dias_bloqueados",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    fecha = table.Column<DateOnly>(type: "date", nullable: false),
                    tipo = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    motivo = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    usuario_admin_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dias_bloqueados", x => x.id);
                    table.ForeignKey(
                        name: "FK_dias_bloqueados_usuarios_admin_usuario_admin_id",
                        column: x => x.usuario_admin_id,
                        principalTable: "usuarios_admin",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "estadisticas_publicas",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    periodo = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    indicador = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    valor = table.Column<decimal>(type: "numeric(12,2)", nullable: false),
                    unidad = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    fecha_referencia = table.Column<DateOnly>(type: "date", nullable: false),
                    usuario_admin_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_estadisticas_publicas", x => x.id);
                    table.ForeignKey(
                        name: "FK_estadisticas_publicas_usuarios_admin_usuario_admin_id",
                        column: x => x.usuario_admin_id,
                        principalTable: "usuarios_admin",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "imagenes_carrusel",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    titulo = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    url_imagen = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    orden = table.Column<int>(type: "integer", nullable: false),
                    activo = table.Column<bool>(type: "boolean", nullable: false),
                    usuario_admin_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_imagenes_carrusel", x => x.id);
                    table.ForeignKey(
                        name: "FK_imagenes_carrusel_usuarios_admin_usuario_admin_id",
                        column: x => x.usuario_admin_id,
                        principalTable: "usuarios_admin",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_colaboradores_dni",
                table: "colaboradores",
                column: "dni",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_dias_bloqueados_fecha",
                table: "dias_bloqueados",
                column: "fecha",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_dias_bloqueados_usuario_admin_id",
                table: "dias_bloqueados",
                column: "usuario_admin_id");

            migrationBuilder.CreateIndex(
                name: "IX_estadisticas_publicas_usuario_admin_id",
                table: "estadisticas_publicas",
                column: "usuario_admin_id");

            migrationBuilder.CreateIndex(
                name: "IX_imagenes_carrusel_usuario_admin_id",
                table: "imagenes_carrusel",
                column: "usuario_admin_id");

            migrationBuilder.CreateIndex(
                name: "IX_planillas_biodigestor_colaborador_id",
                table: "planillas_biodigestor",
                column: "colaborador_id");

            migrationBuilder.CreateIndex(
                name: "IX_planillas_biodigestor_turno_id",
                table: "planillas_biodigestor",
                column: "turno_id");

            migrationBuilder.CreateIndex(
                name: "IX_registro_actividad_colaborador_id",
                table: "registro_actividad",
                column: "colaborador_id");

            migrationBuilder.CreateIndex(
                name: "IX_registro_actividad_turno_id",
                table: "registro_actividad",
                column: "turno_id");

            migrationBuilder.CreateIndex(
                name: "IX_turno_colaboradores_colaborador_id",
                table: "turno_colaboradores",
                column: "colaborador_id");

            migrationBuilder.CreateIndex(
                name: "IX_turno_colaboradores_turno_id_colaborador_id",
                table: "turno_colaboradores",
                columns: new[] { "turno_id", "colaborador_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_usuarios_admin_email",
                table: "usuarios_admin",
                column: "email",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "dias_bloqueados");

            migrationBuilder.DropTable(
                name: "estadisticas_publicas");

            migrationBuilder.DropTable(
                name: "imagenes_carrusel");

            migrationBuilder.DropTable(
                name: "planillas_biodigestor");

            migrationBuilder.DropTable(
                name: "registro_actividad");

            migrationBuilder.DropTable(
                name: "turno_colaboradores");

            migrationBuilder.DropTable(
                name: "usuarios_admin");

            migrationBuilder.DropTable(
                name: "colaboradores");

            migrationBuilder.DropTable(
                name: "turnos");
        }
    }
}
