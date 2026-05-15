using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ManyChat_back.InfraStructre.Migrations
{
    /// <inheritdoc />
    public partial class Broadcast : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsSent",
                table: "Broadcasts");

            migrationBuilder.DropColumn(
                name: "MessageContent",
                table: "Broadcasts");

            migrationBuilder.DropColumn(
                name: "ScheduledAt",
                table: "Broadcasts");

            migrationBuilder.DropColumn(
                name: "Title",
                table: "Broadcasts");

            migrationBuilder.AddColumn<string>(
                name: "Message",
                table: "Broadcasts",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "PublishAt",
                table: "Broadcasts",
                type: "datetime",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "Broadcasts",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "Scheduled");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Message",
                table: "Broadcasts");

            migrationBuilder.DropColumn(
                name: "PublishAt",
                table: "Broadcasts");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "Broadcasts");

            migrationBuilder.AddColumn<bool>(
                name: "IsSent",
                table: "Broadcasts",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "MessageContent",
                table: "Broadcasts",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "ScheduledAt",
                table: "Broadcasts",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "Title",
                table: "Broadcasts",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: false,
                defaultValue: "");
        }
    }
}
