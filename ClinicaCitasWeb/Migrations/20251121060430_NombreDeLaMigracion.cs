using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ClinicaCitasWeb.Migrations
{
    /// <inheritdoc />
    public partial class NombreDeLaMigracion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Email",
                table: "Pacientes",
                newName: "Correo");

            migrationBuilder.AddColumn<string>(
                name: "CMP",
                table: "Medicos",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CMP",
                table: "Medicos");

            migrationBuilder.RenameColumn(
                name: "Correo",
                table: "Pacientes",
                newName: "Email");
        }
    }
}
