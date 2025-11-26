using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedicalChatBot.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddPatientIdToChatRoom : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PatientId",
                table: "ChatRooms",
                type: "TEXT",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PatientId",
                table: "ChatRooms");
        }
    }
}
