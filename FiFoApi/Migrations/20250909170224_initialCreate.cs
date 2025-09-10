using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace FiFoApi.Migrations
{
    /// <inheritdoc />
    public partial class initialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Transactions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Product = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TxnType = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    PricePerUnit = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Transactions", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Transactions",
                columns: new[] { "Id", "Date", "PricePerUnit", "Product", "Quantity", "TxnType" },
                values: new object[,]
                {
                    { 1, new DateTime(2021, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 28m, "Apple", 439, 0 },
                    { 2, new DateTime(2021, 1, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 36m, "Apple", 255, 1 },
                    { 3, new DateTime(2021, 2, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 42m, "Apple", 26, 0 },
                    { 4, new DateTime(2021, 2, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), 13m, "Orange", 356, 0 },
                    { 5, new DateTime(2021, 3, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), 225m, "Papaya", 75, 0 },
                    { 6, new DateTime(2021, 3, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 47m, "Mango", 690, 0 },
                    { 7, new DateTime(2021, 6, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 22m, "Apple", 200, 1 },
                    { 8, new DateTime(2021, 8, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), 227m, "Papaya", 45, 1 },
                    { 9, new DateTime(2021, 9, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), 9m, "Orange", 256, 1 },
                    { 10, new DateTime(2021, 9, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 46.5m, "Mango", 540, 1 },
                    { 11, new DateTime(2021, 10, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), 18m, "Orange", 50, 1 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Transactions");
        }
    }
}
