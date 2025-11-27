using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AccessDataLogic.Migrations
{
    /// <inheritdoc />
    public partial class AgregandoFK : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Pagos_Gastos_GastoId",
                table: "Pagos");

            migrationBuilder.DropForeignKey(
                name: "FK_Pagos_Usuarios_UsuarioId",
                table: "Pagos");

            migrationBuilder.RenameColumn(
                name: "UsuarioId",
                table: "Pagos",
                newName: "usuarioId");

            migrationBuilder.RenameColumn(
                name: "GastoId",
                table: "Pagos",
                newName: "gastoId");

            migrationBuilder.RenameIndex(
                name: "IX_Pagos_UsuarioId",
                table: "Pagos",
                newName: "IX_Pagos_usuarioId");

            migrationBuilder.RenameIndex(
                name: "IX_Pagos_GastoId",
                table: "Pagos",
                newName: "IX_Pagos_gastoId");

            migrationBuilder.AddForeignKey(
                name: "FK_Pagos_Gastos_gastoId",
                table: "Pagos",
                column: "gastoId",
                principalTable: "Gastos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Pagos_Usuarios_usuarioId",
                table: "Pagos",
                column: "usuarioId",
                principalTable: "Usuarios",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Pagos_Gastos_gastoId",
                table: "Pagos");

            migrationBuilder.DropForeignKey(
                name: "FK_Pagos_Usuarios_usuarioId",
                table: "Pagos");

            migrationBuilder.RenameColumn(
                name: "usuarioId",
                table: "Pagos",
                newName: "UsuarioId");

            migrationBuilder.RenameColumn(
                name: "gastoId",
                table: "Pagos",
                newName: "GastoId");

            migrationBuilder.RenameIndex(
                name: "IX_Pagos_usuarioId",
                table: "Pagos",
                newName: "IX_Pagos_UsuarioId");

            migrationBuilder.RenameIndex(
                name: "IX_Pagos_gastoId",
                table: "Pagos",
                newName: "IX_Pagos_GastoId");

            migrationBuilder.AddForeignKey(
                name: "FK_Pagos_Gastos_GastoId",
                table: "Pagos",
                column: "GastoId",
                principalTable: "Gastos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Pagos_Usuarios_UsuarioId",
                table: "Pagos",
                column: "UsuarioId",
                principalTable: "Usuarios",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
