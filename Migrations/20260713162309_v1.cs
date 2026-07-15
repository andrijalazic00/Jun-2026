using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApp.Migrations
{
    /// <inheritdoc />
    public partial class v1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "materials",
                columns: table => new
                {
                    ID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Color = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_materials", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "siloses",
                columns: table => new
                {
                    ID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Capacity = table.Column<float>(type: "REAL", nullable: false),
                    CurrentAmount = table.Column<float>(type: "REAL", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_siloses", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "contents",
                columns: table => new
                {
                    ID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Amount = table.Column<float>(type: "REAL", nullable: false),
                    DateOfPouring = table.Column<DateTime>(type: "TEXT", nullable: false),
                    SilosUsedID = table.Column<int>(type: "INTEGER", nullable: true),
                    MaterialPouredID = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_contents", x => x.ID);
                    table.ForeignKey(
                        name: "FK_contents_materials_MaterialPouredID",
                        column: x => x.MaterialPouredID,
                        principalTable: "materials",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_contents_siloses_SilosUsedID",
                        column: x => x.SilosUsedID,
                        principalTable: "siloses",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateIndex(
                name: "IX_contents_MaterialPouredID",
                table: "contents",
                column: "MaterialPouredID");

            migrationBuilder.CreateIndex(
                name: "IX_contents_SilosUsedID",
                table: "contents",
                column: "SilosUsedID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "contents");

            migrationBuilder.DropTable(
                name: "materials");

            migrationBuilder.DropTable(
                name: "siloses");
        }
    }
}
