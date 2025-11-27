using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AccessDataLogic.Migrations
{
    /// <inheritdoc />
    public partial class ArreglandoPagos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "email_Email",
                table: "Usuarios",
                newName: "Email_Email");

            migrationBuilder.RenameColumn(
                name: "MontoAPagar",
                table: "Pagos",
                newName: "MontoRestanteAPagar");

            migrationBuilder.AddColumn<int>(
                name: "MontoPago",
                table: "Pagos",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MontoPago",
                table: "Pagos");

            migrationBuilder.RenameColumn(
                name: "Email_Email",
                table: "Usuarios",
                newName: "email_Email");

            migrationBuilder.RenameColumn(
                name: "MontoRestanteAPagar",
                table: "Pagos",
                newName: "MontoAPagar");
        }
    }
}
