using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace soru_tabanli_sosyal_platform.Migrations
{
    /// <inheritdoc />
    public partial class initial10 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.DropColumn(
            //    name: "QuestionsId",
            //    table: "comments");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.AddColumn<int>(
            //    name: "QuestionsId",
            //    table: "comments",
            //    type: "integer",
            //    nullable: false,
            //    defaultValue: 0);
        }
    }
}
