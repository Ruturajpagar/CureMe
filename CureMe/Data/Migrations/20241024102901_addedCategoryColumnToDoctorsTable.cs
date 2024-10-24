using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CureMe.Data.Migrations
{
    /// <inheritdoc />
    public partial class addedCategoryColumnToDoctorsTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Category",
                table: "DoctorsDetails",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Category",
                table: "DoctorsDetails");
        }
    }
}
