using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace NorbitPizza.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    TotalTrx = table.Column<decimal>(type: "TEXT", nullable: false),
                    TotalUsdt = table.Column<decimal>(type: "TEXT", nullable: false),
                    Status = table.Column<string>(type: "TEXT", nullable: false),
                    CustomerWallet = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Pizzas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Description = table.Column<string>(type: "TEXT", nullable: false),
                    PriceTrx = table.Column<decimal>(type: "TEXT", nullable: false),
                    PriceUsdt = table.Column<decimal>(type: "TEXT", nullable: false),
                    Category = table.Column<string>(type: "TEXT", nullable: false),
                    Size = table.Column<string>(type: "TEXT", nullable: false),
                    ImageUrl = table.Column<string>(type: "TEXT", nullable: false),
                    IsSpicy = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pizzas", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "OrderItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    OrderId = table.Column<int>(type: "INTEGER", nullable: false),
                    PizzaId = table.Column<int>(type: "INTEGER", nullable: false),
                    PizzaName = table.Column<string>(type: "TEXT", nullable: false),
                    PriceTrx = table.Column<decimal>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrderItems_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Pizzas",
                columns: new[] { "Id", "Category", "Description", "ImageUrl", "IsSpicy", "Name", "PriceTrx", "PriceUsdt", "Size" },
                values: new object[,]
                {
                    { 1, "veg", "Томатный соус, моцарелла, базилик", "https://i.ibb.co.com/0jG2Z1K/p1.jpg", false, "Маргарита", 28m, 6.72m, "30" },
                    { 2, "meat", "Острая пепперони, томатный соус", "https://i.ibb.co.com/5Tp5T5k/p2.jpg", true, "Пепперони", 38m, 9.12m, "40" },
                    { 3, "veg", "Моцарелла, дор-блю, пармезан, чеддер", "https://i.ibb.co.com/8Xg3nYp/p3.jpg", false, "4 Сыра", 42m, 10.08m, "30" },
                    { 4, "meat,spicy", "Халапеньо, чоризо, острый соус", "https://i.ibb.co.com/3d5d5dL/p4.jpg", true, "Дьявольская", 45m, 10.80m, "40" },
                    { 5, "meat", "Курица, ананасы — спорно, но вкусно", "https://i.ibb.co.com/8r5k5kR/p5.jpg", false, "Гавайская", 40m, 9.60m, "40" },
                    { 6, "meat,spicy", "Всё и сразу + секретный инопланетный соус", "https://i.ibb.co.com/0qW0q0W/p6.jpg", true, "Norbit Специальная", 66m, 15.84m, "40" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_OrderItems_OrderId",
                table: "OrderItems",
                column: "OrderId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OrderItems");

            migrationBuilder.DropTable(
                name: "Pizzas");

            migrationBuilder.DropTable(
                name: "Orders");
        }
    }
}
