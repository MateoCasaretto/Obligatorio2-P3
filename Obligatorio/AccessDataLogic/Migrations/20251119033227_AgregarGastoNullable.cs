using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AccessDataLogic.Migrations
{
    /// <inheritdoc />
    public partial class AgregarGastoNullable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "GastoId",
                table: "Registros",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Registros_GastoId",
                table: "Registros",
                column: "GastoId");

            migrationBuilder.AddForeignKey(
                name: "FK_Registros_Gastos_GastoId",
                table: "Registros",
                column: "GastoId",
                principalTable: "Gastos",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Registros_Gastos_GastoId",
                table: "Registros");

            migrationBuilder.DropIndex(
                name: "IX_Registros_GastoId",
                table: "Registros");

            migrationBuilder.DropColumn(
                name: "GastoId",
                table: "Registros");
        }
    }
}
