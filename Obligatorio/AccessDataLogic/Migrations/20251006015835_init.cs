using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AccessDataLogic.Migrations
{
    /// <inheritdoc />
    public partial class init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "UsuarioId",
                table: "Registros",
                newName: "usuarioId");

            migrationBuilder.CreateIndex(
                name: "IX_Registros_usuarioId",
                table: "Registros",
                column: "usuarioId");

            migrationBuilder.AddForeignKey(
                name: "FK_Registros_Usuarios_usuarioId",
                table: "Registros",
                column: "usuarioId",
                principalTable: "Usuarios",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Registros_Usuarios_usuarioId",
                table: "Registros");

            migrationBuilder.DropIndex(
                name: "IX_Registros_usuarioId",
                table: "Registros");

            migrationBuilder.RenameColumn(
                name: "usuarioId",
                table: "Registros",
                newName: "UsuarioId");
        }
    }
}
