using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace soru_tabanli_sosyal_platform.Migrations
{
    /// <inheritdoc />
    public partial class initial11 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "CreateDate",
                table: "users",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedDate",
                table: "users",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "UpdatedUser",
                table: "users",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreateDate",
                table: "usercontext",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedDate",
                table: "usercontext",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "UpdatedUser",
                table: "usercontext",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreateDate",
                table: "roles",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedDate",
                table: "roles",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "UpdatedUser",
                table: "roles",
                type: "integer",
                nullable: true);

            //migrationBuilder.AddColumn<DateTime>(
            //    name: "CreateDate",
            //    table: "questions",
            //    type: "timestamp with time zone",
            //    nullable: true);

            //migrationBuilder.AddColumn<DateTime>(
            //    name: "UpdatedDate",
            //    table: "questions",
            //    type: "timestamp with time zone",
            //    nullable: true);

            //migrationBuilder.AddColumn<int>(
            //    name: "UpdatedUser",
            //    table: "questions",
            //    type: "integer",
            //    nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreateDate",
                table: "jobs",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedDate",
                table: "jobs",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "UpdatedUser",
                table: "jobs",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreateDate",
                table: "comments",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedDate",
                table: "comments",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "UpdatedUser",
                table: "comments",
                type: "integer",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreateDate",
                table: "users");

            migrationBuilder.DropColumn(
                name: "UpdatedDate",
                table: "users");

            migrationBuilder.DropColumn(
                name: "UpdatedUser",
                table: "users");

            migrationBuilder.DropColumn(
                name: "CreateDate",
                table: "usercontext");

            migrationBuilder.DropColumn(
                name: "UpdatedDate",
                table: "usercontext");

            migrationBuilder.DropColumn(
                name: "UpdatedUser",
                table: "usercontext");

            migrationBuilder.DropColumn(
                name: "CreateDate",
                table: "roles");

            migrationBuilder.DropColumn(
                name: "UpdatedDate",
                table: "roles");

            migrationBuilder.DropColumn(
                name: "UpdatedUser",
                table: "roles");

            //migrationBuilder.DropColumn(
            //    name: "CreateDate",
            //    table: "questions");

            //migrationBuilder.DropColumn(
            //    name: "UpdatedDate",
            //    table: "questions");

            //migrationBuilder.DropColumn(
            //    name: "UpdatedUser",
            //    table: "questions");

            migrationBuilder.DropColumn(
                name: "CreateDate",
                table: "jobs");

            migrationBuilder.DropColumn(
                name: "UpdatedDate",
                table: "jobs");

            migrationBuilder.DropColumn(
                name: "UpdatedUser",
                table: "jobs");

            migrationBuilder.DropColumn(
                name: "CreateDate",
                table: "comments");

            migrationBuilder.DropColumn(
                name: "UpdatedDate",
                table: "comments");

            migrationBuilder.DropColumn(
                name: "UpdatedUser",
                table: "comments");
        }
    }
}
