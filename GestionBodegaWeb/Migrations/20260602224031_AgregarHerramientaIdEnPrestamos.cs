using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestionBodegaWeb.Migrations
{
    /// <inheritdoc />
    public partial class AgregarHerramientaIdEnPrestamos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Herramienta",
                table: "Prestamos");

            migrationBuilder.AddColumn<int>(
                name: "HerramientaId",
                table: "Prestamos",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Prestamos_HerramientaId",
                table: "Prestamos",
                column: "HerramientaId");

            migrationBuilder.AddForeignKey(
                name: "FK_Prestamos_Herramientas_HerramientaId",
                table: "Prestamos",
                column: "HerramientaId",
                principalTable: "Herramientas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Prestamos_Herramientas_HerramientaId",
                table: "Prestamos");

            migrationBuilder.DropIndex(
                name: "IX_Prestamos_HerramientaId",
                table: "Prestamos");

            migrationBuilder.DropColumn(
                name: "HerramientaId",
                table: "Prestamos");

            migrationBuilder.AddColumn<string>(
                name: "Herramienta",
                table: "Prestamos",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
