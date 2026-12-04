using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EfCodeFirst.Migrations
{
    /// <inheritdoc />
    public partial class AjoutNombrePages : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "NombrePages",
                table: "Livres",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "NombrePages",
                table: "Livres");
        }
    }
}
