using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ManyChat_back.InfraStructre.Migrations
{
    /// <inheritdoc />
    public partial class notifyme : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "LastInteractionAt",
                table: "Subscribers",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "NotificationEnabled",
                table: "Subscribers",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LastInteractionAt",
                table: "Subscribers");

            migrationBuilder.DropColumn(
                name: "NotificationEnabled",
                table: "Subscribers");
        }
    }
}
