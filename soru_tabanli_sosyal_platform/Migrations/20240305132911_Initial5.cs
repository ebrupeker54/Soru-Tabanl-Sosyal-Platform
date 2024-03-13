using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace soru_tabanli_sosyal_platform.Migrations
{
    /// <inheritdoc />
    public partial class Initial5 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CreateUser",
                table: "comments",
                type: "integer",
                nullable: true);

            //migrationBuilder.AddColumn<int>(
            //    name: "QuestionsId",
            //    table: "comments",
            //    type: "integer",
            //    nullable: false,
            //    defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "usercontext",
                columns: table => new
                {
                    usercontext_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Image = table.Column<string>(type: "text", nullable: true),
                    name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    surname = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    resume = table.Column<string>(type: "text", nullable: true),
                    CreateUser = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_usercontext", x => x.usercontext_id);
                });

            //migrationBuilder.CreateIndex(
            //    name: "IX_comments_QuestionsId",
            //    table: "comments",
            //    column: "QuestionsId");

            //migrationBuilder.AddForeignKey(
            //    name: "FK_comments_quesitons_QuestionsId",
            //    table: "comments",
            //    column: "QuestionsId",
            //    principalTable: "quesitons",
            //    principalColumn: "quesitons_id",
            //    onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.DropForeignKey(
            //    name: "FK_comments_quesitons_QuestionsId",
            //    table: "comments");

            migrationBuilder.DropTable(
                name: "usercontext");

            //migrationBuilder.DropIndex(
            //    name: "IX_comments_QuestionsId",
            //    table: "comments");

            migrationBuilder.DropColumn(
                name: "CreateUser",
                table: "comments");

            //migrationBuilder.DropColumn(
            //    name: "QuestionsId",
            //    table: "comments");
        }
    }
}
