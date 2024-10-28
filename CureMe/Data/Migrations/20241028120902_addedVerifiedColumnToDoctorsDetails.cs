using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CureMe.Data.Migrations
{
    /// <inheritdoc />
    public partial class addedVerifiedColumnToDoctorsDetails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Verified",
                table: "DoctorsDetails",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Verified",
                table: "DoctorsDetails");
        }
    }
}
