using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Catalog.Infrastructure.Persistencia.Migraciones
{
    /// <inheritdoc />
    public partial class AgregarGenero : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "genero",
                table: "productos",
                type: "character varying(10)",
                maxLength: 10,
                nullable: false,
                defaultValue: "Unisex");

            migrationBuilder.CreateIndex(
                name: "IX_productos_genero",
                table: "productos",
                column: "genero");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_productos_genero",
                table: "productos");

            migrationBuilder.DropColumn(
                name: "genero",
                table: "productos");
        }
    }
}
