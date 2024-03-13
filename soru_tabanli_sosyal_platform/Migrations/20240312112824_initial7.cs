using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace soru_tabanli_sosyal_platform.Migrations
{
    /// <inheritdoc />
    public partial class initial7 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.DropForeignKey(
            //    name: "FK_comments_quesitons_QuestionsId",
            //    table: "comments");

            //migrationBuilder.DropPrimaryKey(
            //    name: "PK_quesitons",
            //    table: "quesitons");

            //migrationBuilder.RenameTable(
            //    name: "quesitons",
            //    newName: "questions");

            //migrationBuilder.RenameColumn(
            //    name: "quesitons_id",
            //    table: "questions",
            //    newName: "questions_id");

            //migrationBuilder.AddColumn<int>(
            //    name: "CreateUser",
            //    table: "questions",
            //    type: "integer",
            //    nullable: true);

            //migrationBuilder.AddPrimaryKey(
            //    name: "PK_questions",
            //    table: "questions",
            //    column: "questions_id");

            migrationBuilder.CreateTable(
                name: "jobs",
                columns: table => new
                {
                    jobs_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: true),
                    CreateUser = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_jobs", x => x.jobs_id);
                });

            migrationBuilder.CreateTable(
                name: "roles",
                columns: table => new
                {
                    roles_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: true),
                    CreateUser = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_roles", x => x.roles_id);
                });

            migrationBuilder.CreateTable(
                name: "users",
                columns: table => new
                {
                    users_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserName = table.Column<string>(type: "text", nullable: true),
                    Password = table.Column<string>(type: "text", nullable: true),
                    CreateUser = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_users", x => x.users_id);
                });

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

            migrationBuilder.DropTable(
                name: "jobs");

            migrationBuilder.DropTable(
                name: "roles");

            migrationBuilder.DropTable(
                name: "users");

            //migrationBuilder.DropPrimaryKey(
            //    name: "PK_questions",
            //    table: "questions");

            migrationBuilder.DropColumn(
                name: "CreateUser",
                table: "questions");

            //migrationBuilder.RenameTable(
            //    name: "questions",
            //    newName: "quesitons");

            //migrationBuilder.RenameColumn(
            //    name: "questions_id",
            //    table: "quesitons",
            //    newName: "quesitons_id");

            //migrationBuilder.AddPrimaryKey(
            //    name: "PK_quesitons",
            //    table: "quesitons",
            //    column: "quesitons_id");

            //migrationBuilder.AddForeignKey(
            //    name: "FK_comments_quesitons_QuestionsId",
            //    table: "comments",
            //    column: "QuestionsId",
            //    principalTable: "quesitons",
            //    principalColumn: "quesitons_id",
            //    onDelete: ReferentialAction.Cascade);
        }
    }
}
