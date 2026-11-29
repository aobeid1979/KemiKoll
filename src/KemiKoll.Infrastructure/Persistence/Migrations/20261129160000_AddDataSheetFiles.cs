using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KemiKoll.Infrastructure.Persistence.Migrations
{
    /// <summary>
    /// Adds the table for the PDF files of the safety data sheets (decision 0008).
    /// Existing data sheets have no file; they keep working, without "Open PDF".
    /// </summary>
    public partial class AddDataSheetFiles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "safety_data_sheet_files",
                columns: table => new
                {
                    sheet_id = table.Column<Guid>(type: "uuid", nullable: false),
                    content = table.Column<byte[]>(type: "bytea", nullable: false),
                    size_bytes = table.Column<int>(type: "integer", nullable: false),
                    stored_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_safety_data_sheet_files", x => x.sheet_id);
                    table.ForeignKey(
                        name: "FK_safety_data_sheet_files_safety_data_sheets_sheet_id",
                        column: x => x.sheet_id,
                        principalTable: "safety_data_sheets",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "safety_data_sheet_files");
        }
    }
}
