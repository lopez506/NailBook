using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace NailBook.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("Npgsql:PostgresExtension:btree_gist", ",,");

            migrationBuilder.CreateTable(
                name: "service_category",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    sort_order = table.Column<int>(type: "integer", nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_service_category", x => x.id);
                });

            migrationBuilder.InsertData(
                table: "service_category",
                columns: new[] { "id", "is_active", "name", "sort_order" },
                values: new object[,]
                {
                    { new Guid("019a0000-0000-7000-8000-000000000001"), true, "Acrílicas", 1 },
                    { new Guid("019a0000-0000-7000-8000-000000000002"), true, "Gel", 2 },
                    { new Guid("019a0000-0000-7000-8000-000000000003"), true, "Nail art", 3 },
                    { new Guid("019a0000-0000-7000-8000-000000000004"), true, "Pedicure", 4 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "service_category");
        }
    }
}
