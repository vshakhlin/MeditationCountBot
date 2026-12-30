using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MeditationCountBot.Migrations
{
    /// <inheritdoc />
    public partial class AddMessageThreadId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "message_thread_id",
                table: "Chats",
                type: "integer",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "message_thread_id",
                table: "Chats");
        }
    }
}
