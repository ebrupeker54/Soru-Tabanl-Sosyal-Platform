using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace soru_tabanli_sosyal_platform.Migrations
{
    /// <inheritdoc />
    public partial class initial4 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.CreateTable(
            //    name: "quesitons",
            //    columns: table => new
            //    {
            //        quesitons_id = table.Column<int>(type: "integer", nullable: false)
            //            .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
            //        content = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
            //        StarDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
            //        EndDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
            //        IsExpired = table.Column<bool>(type: "boolean", nullable: false)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PK_quesitons", x => x.quesitons_id);
            //    });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.DropTable(
            //    name: "quesitons");
        }
    }
}
