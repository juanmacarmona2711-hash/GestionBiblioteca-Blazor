using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BiblioBack.Migrations
{
    /// <inheritdoc />
    public partial class Inicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "lectores",
                columns: table => new
                {
                    identificacion = table.Column<int>(type: "int", nullable: false),
                    nombre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    tipo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    telefono = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_lectores", x => x.identificacion);
                });

            migrationBuilder.CreateTable(
                name: "libros",
                columns: table => new
                {
                    codigo = table.Column<int>(type: "int", nullable: false),
                    titulo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    autor = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    estado = table.Column<string>(type: "nvarchar(max)", nullable: false, defaultValue: "Disponible")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_libros", x => x.codigo);
                });
         
            migrationBuilder.CreateTable(
                name: "usuarios",
                columns: table => new
                {
                    usuario = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    clave = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    rol = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_usuarios", x => x.usuario);
                });
         
            migrationBuilder.CreateTable(
                name: "prestamos",
                columns: table => new
                {
                    id_prestamo = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    identificacion_lector = table.Column<int>(type: "int", nullable: false),
                    codigo_libro = table.Column<int>(type: "int", nullable: false),
                    fecha_prestamo = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    fecha_devolucion = table.Column<DateTime>(type: "datetime2", nullable: true),
                    estado_prestamo = table.Column<string>(type: "nvarchar(max)", nullable: false, defaultValue: "Activo")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_prestamos", x => x.id_prestamo);
                    table.ForeignKey(
                        name: "FK_prestamos_lectores_identificacion_lector",
                        column: x => x.identificacion_lector,
                        principalTable: "lectores",
                        principalColumn: "identificacion",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_prestamos_libros_codigo_libro",
                        column: x => x.codigo_libro,
                        principalTable: "libros",
                        principalColumn: "codigo",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_prestamos_codigo_libro",
                table: "prestamos",
                column: "codigo_libro");

            migrationBuilder.CreateIndex(
                name: "IX_prestamos_identificacion_lector",
                table: "prestamos",
                column: "identificacion_lector");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "prestamos");

            migrationBuilder.DropTable(
                name: "usuarios");

            migrationBuilder.DropTable(
                name: "lectores");

            migrationBuilder.DropTable(
                name: "libros");
        }
    }
}
