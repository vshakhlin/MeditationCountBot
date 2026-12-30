using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MeditationCountBot.Migrations
{
    /// <inheritdoc />
    public partial class MigrationFromJson : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "backup_continuously_days",
                table: "ChatUsers",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "backup_last_meditation",
                table: "ChatUsers",
                type: "timestamp without time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "best_continuously_days",
                table: "ChatUsers",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "continuously_days",
                table: "ChatUsers",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "last_meditation",
                table: "ChatUsers",
                type: "timestamp without time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "total_time",
                table: "ChatUsers",
                type: "TEXT",
                nullable: false,
                defaultValue: "00:00:00");

            migrationBuilder.AddColumn<string>(
                name: "best_time",
                table: "Chats",
                type: "TEXT",
                nullable: false,
                defaultValue: "00:00:00");

            migrationBuilder.AddColumn<string>(
                name: "language",
                table: "Chats",
                type: "character varying",
                nullable: false,
                defaultValue: "ru");

            migrationBuilder.AddColumn<string>(
                name: "timezone",
                table: "Chats",
                type: "TEXT",
                nullable: false,
                defaultValue: "00:00:00");

            migrationBuilder.AddColumn<string>(
                name: "total_time",
                table: "Chats",
                type: "TEXT",
                nullable: false,
                defaultValue: "00:00:00");

            migrationBuilder.AddColumn<string>(
                name: "yesterday_time",
                table: "Chats",
                type: "TEXT",
                nullable: false,
                defaultValue: "00:00:00");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "backup_continuously_days",
                table: "ChatUsers");

            migrationBuilder.DropColumn(
                name: "backup_last_meditation",
                table: "ChatUsers");

            migrationBuilder.DropColumn(
                name: "best_continuously_days",
                table: "ChatUsers");

            migrationBuilder.DropColumn(
                name: "continuously_days",
                table: "ChatUsers");

            migrationBuilder.DropColumn(
                name: "last_meditation",
                table: "ChatUsers");

            migrationBuilder.DropColumn(
                name: "total_time",
                table: "ChatUsers");

            migrationBuilder.DropColumn(
                name: "best_time",
                table: "Chats");

            migrationBuilder.DropColumn(
                name: "language",
                table: "Chats");

            migrationBuilder.DropColumn(
                name: "timezone",
                table: "Chats");

            migrationBuilder.DropColumn(
                name: "total_time",
                table: "Chats");

            migrationBuilder.DropColumn(
                name: "yesterday_time",
                table: "Chats");
        }
    }
}
