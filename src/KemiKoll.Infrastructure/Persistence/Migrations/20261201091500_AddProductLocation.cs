using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KemiKoll.Infrastructure.Persistence.Migrations
{
    /// <summary>
    /// Adds the optional location of a product ("Paint room", "Chemical cabinet 1").
    /// Existing products get no location (NULL).
    /// </summary>
    public partial class AddProductLocation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "location",
                table: "products",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "location",
                table: "products");
        }
    }
}
