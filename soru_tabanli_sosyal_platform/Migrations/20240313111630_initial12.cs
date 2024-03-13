using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace soru_tabanli_sosyal_platform.Migrations
{
    /// <inheritdoc />
    public partial class initial12 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.AddColumn<int>(
            //    name: "QuestionsId",
            //    table: "comments",
            //    type: "integer",
            //    nullable: false,
            //    defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "questions",
                columns: table => new
                {
                    questions_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    content = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    StartDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    EndDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IsExpired = table.Column<bool>(type: "boolean", nullable: false),
                    CreateUser = table.Column<int>(type: "integer", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UpdatedUser = table.Column<int>(type: "integer", nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_questions", x => x.questions_id);
                });

            //migrationBuilder.CreateIndex(
            //    name: "IX_comments_QuestionsId",
            //    table: "comments",
            //    column: "QuestionsId");

            //migrationBuilder.AddForeignKey(
            //    name: "FK_comments_questions_QuestionsId",
            //    table: "comments",
            //    column: "QuestionsId",
            //    principalTable: "questions",
            //    principalColumn: "questions_id",
            //    onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.DropForeignKey(
            //    name: "FK_comments_questions_QuestionsId",
            //    table: "comments");

            //migrationBuilder.DropTable(
            //    name: "questions");

            //migrationBuilder.DropIndex(
            //    name: "IX_comments_QuestionsId",
            //    table: "comments");

            //migrationBuilder.DropColumn(
            //    name: "QuestionsId",
            //    table: "comments");
        }
    }
}
