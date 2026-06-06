using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestionBodegaWeb.Migrations
{
    /// <inheritdoc />
    public partial class RelacionProveedorProductos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ProveedorId",
                table: "Materiales",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ProveedorId",
                table: "Herramientas",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Materiales_ProveedorId",
                table: "Materiales",
                column: "ProveedorId");

            migrationBuilder.CreateIndex(
                name: "IX_Herramientas_ProveedorId",
                table: "Herramientas",
                column: "ProveedorId");

            migrationBuilder.AddForeignKey(
                name: "FK_Herramientas_Proveedores_ProveedorId",
                table: "Herramientas",
                column: "ProveedorId",
                principalTable: "Proveedores",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Materiales_Proveedores_ProveedorId",
                table: "Materiales",
                column: "ProveedorId",
                principalTable: "Proveedores",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Herramientas_Proveedores_ProveedorId",
                table: "Herramientas");

            migrationBuilder.DropForeignKey(
                name: "FK_Materiales_Proveedores_ProveedorId",
                table: "Materiales");

            migrationBuilder.DropIndex(
                name: "IX_Materiales_ProveedorId",
                table: "Materiales");

            migrationBuilder.DropIndex(
                name: "IX_Herramientas_ProveedorId",
                table: "Herramientas");

            migrationBuilder.DropColumn(
                name: "ProveedorId",
                table: "Materiales");

            migrationBuilder.DropColumn(
                name: "ProveedorId",
                table: "Herramientas");
        }
    }
}
