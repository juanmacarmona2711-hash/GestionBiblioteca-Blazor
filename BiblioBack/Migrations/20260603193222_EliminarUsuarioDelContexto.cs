using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BiblioBack.Migrations
{
    /// <inheritdoc />
    public partial class EliminarUsuarioDelContexto : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "usuarios");

            migrationBuilder.AlterColumn<string>(
                name: "titulo",
                table: "libros",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "estado",
                table: "libros",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "Disponible",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldDefaultValue: "Disponible");

            migrationBuilder.AlterColumn<string>(
                name: "autor",
                table: "libros",
                type: "nvarchar(80)",
                maxLength: 80,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "titulo",
                table: "libros",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "estado",
                table: "libros",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "Disponible",
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20,
                oldDefaultValue: "Disponible");

            migrationBuilder.AlterColumn<string>(
                name: "autor",
                table: "libros",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(80)",
                oldMaxLength: 80);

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
        }
    }
}
