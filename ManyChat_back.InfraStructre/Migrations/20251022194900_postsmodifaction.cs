using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ManyChat_back.InfraStructre.Migrations
{
    /// <inheritdoc />
    public partial class postsmodifaction : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "PublishAt",
                table: "Posts",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "facebookPageId",
                table: "Posts",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "pagefacebookid",
                table: "Posts",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Posts_facebookPageId",
                table: "Posts",
                column: "facebookPageId");

            migrationBuilder.AddForeignKey(
                name: "FK_Posts_PagesFacebook_facebookPageId",
                table: "Posts",
                column: "facebookPageId",
                principalTable: "PagesFacebook",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Posts_PagesFacebook_facebookPageId",
                table: "Posts");

            migrationBuilder.DropIndex(
                name: "IX_Posts_facebookPageId",
                table: "Posts");

            migrationBuilder.DropColumn(
                name: "PublishAt",
                table: "Posts");

            migrationBuilder.DropColumn(
                name: "facebookPageId",
                table: "Posts");

            migrationBuilder.DropColumn(
                name: "pagefacebookid",
                table: "Posts");
        }
    }
}
