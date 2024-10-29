using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CureMe.Data.Migrations
{
    /// <inheritdoc />
    public partial class addedUserNameColumnToAppointments : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "UserName",
                table: "Appointment",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "UserName",
                table: "Appointment");
        }
    }
}
