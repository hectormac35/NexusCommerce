using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Catalog.Infrastructure.Persistencia.Migraciones
{
    /// <inheritdoc />
    public partial class AgregarDatosTienda : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string[]>(
                name: "colores",
                table: "productos",
                type: "text[]",
                nullable: false,
                defaultValue: new string[0]);

            migrationBuilder.AddColumn<string[]>(
                name: "imagenes_url",
                table: "productos",
                type: "text[]",
                nullable: false,
                defaultValue: new string[0]);

            migrationBuilder.AddColumn<string>(
                name: "slug",
                table: "productos",
                type: "character varying(160)",
                maxLength: 160,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string[]>(
                name: "tallas",
                table: "productos",
                type: "text[]",
                nullable: false,
                defaultValue: new string[0]);

            migrationBuilder.CreateIndex(
                name: "IX_productos_slug",
                table: "productos",
                column: "slug",
                unique: true,
                filter: "slug <> ''");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_productos_slug",
                table: "productos");

            migrationBuilder.DropColumn(
                name: "colores",
                table: "productos");

            migrationBuilder.DropColumn(
                name: "imagenes_url",
                table: "productos");

            migrationBuilder.DropColumn(
                name: "slug",
                table: "productos");

            migrationBuilder.DropColumn(
                name: "tallas",
                table: "productos");
        }
    }
}
