using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace soru_tabanli_sosyal_platform.Migrations
{
    /// <inheritdoc />
    public partial class initialize14 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "RolesId",
                table: "users",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "JobsId",
                table: "usercontext",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "UsersId",
                table: "usercontext",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            //migrationBuilder.AddColumn<int>(
            //    name: "QuestionsId",
            //    table: "comments",
            //    type: "integer",
            //    nullable: false,
            //    defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "UsersId",
                table: "comments",
                type: "integer",
                nullable: false,
                defaultValue: 0);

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

            //migrationBuilder.DropIndex(
            //    name: "IX_comments_QuestionsId",
            //    table: "comments");

            migrationBuilder.DropColumn(
                name: "RolesId",
                table: "users");

            migrationBuilder.DropColumn(
                name: "JobsId",
                table: "usercontext");

            migrationBuilder.DropColumn(
                name: "UsersId",
                table: "usercontext");

            migrationBuilder.DropColumn(
                name: "QuestionsId",
                table: "comments");

            migrationBuilder.DropColumn(
                name: "UsersId",
                table: "comments");
        }
    }
}
