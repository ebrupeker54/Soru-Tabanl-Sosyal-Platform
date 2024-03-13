using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace soru_tabanli_sosyal_platform.Migrations
{
    /// <inheritdoc />
    public partial class initial8 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.DropForeignKey(
            //    name: "FK_comments_questions_QuestionsId",
            //    table: "comments");

            //migrationBuilder.DropIndex(
            //    name: "IX_comments_QuestionsId",
            //    table: "comments");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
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
    }
}
