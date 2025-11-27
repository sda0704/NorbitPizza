using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NorbitPizza.Migrations
{
    /// <inheritdoc />
    public partial class UpdatePizzaImages : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Pizzas",
                keyColumn: "Id",
                keyValue: 1,
                column: "ImageUrl",
                value: "https://i.imgur.com/F7lo5P0.jpeg");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Pizzas",
                keyColumn: "Id",
                keyValue: 1,
                column: "ImageUrl",
                value: "https://i.ibb.co.com/0jG2Z1K/p1.jpg");
        }
    }
}
