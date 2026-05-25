using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace InventoryApp.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    Category = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    SKU = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Price = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    Quantity = table.Column<int>(type: "integer", nullable: false),
                    Supplier = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "Category", "CreatedAt", "Description", "Name", "Price", "Quantity", "SKU", "Supplier", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, "Electronics", new DateTime(2026, 4, 13, 3, 42, 14, 69, DateTimeKind.Utc).AddTicks(3278), "Ergonomic wireless keyboard with backlight", "Wireless Keyboard", 79.99m, 45, "ELEC-001", "TechSupply Co.", new DateTime(2026, 4, 13, 3, 42, 14, 69, DateTimeKind.Utc).AddTicks(3278) },
                    { 2, "Electronics", new DateTime(2026, 4, 13, 3, 42, 14, 69, DateTimeKind.Utc).AddTicks(3281), "7-port USB-C hub with HDMI and SD card", "USB-C Hub 7-Port", 49.99m, 8, "ELEC-002", "TechSupply Co.", new DateTime(2026, 4, 13, 3, 42, 14, 69, DateTimeKind.Utc).AddTicks(3281) },
                    { 3, "Furniture", new DateTime(2026, 4, 13, 3, 42, 14, 69, DateTimeKind.Utc).AddTicks(3283), "Anti-fatigue mat for standing desks", "Standing Desk Mat", 39.95m, 0, "FURN-001", "OfficePlus", new DateTime(2026, 4, 13, 3, 42, 14, 69, DateTimeKind.Utc).AddTicks(3284) },
                    { 4, "Stationery", new DateTime(2026, 4, 13, 3, 42, 14, 69, DateTimeKind.Utc).AddTicks(3285), "Pack of 5 A5 lined notebooks", "Notebook A5 Pack", 12.50m, 200, "STAT-001", "PaperWorld", new DateTime(2026, 4, 13, 3, 42, 14, 69, DateTimeKind.Utc).AddTicks(3286) },
                    { 5, "Furniture", new DateTime(2026, 4, 13, 3, 42, 14, 69, DateTimeKind.Utc).AddTicks(3287), "Adjustable single monitor arm", "Monitor Arm", 89.00m, 22, "FURN-002", "OfficePlus", new DateTime(2026, 4, 13, 3, 42, 14, 69, DateTimeKind.Utc).AddTicks(3288) }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Products_SKU",
                table: "Products",
                column: "SKU",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Products");
        }
    }
}
