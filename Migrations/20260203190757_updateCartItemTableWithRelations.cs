using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace E_CommerceApi.Migrations
{
    /// <inheritdoc />
    public partial class updateCartItemTableWithRelations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ProductId",
                table: "Cart Items",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Cart Items_ProductId",
                table: "Cart Items",
                column: "ProductId");

            migrationBuilder.AddForeignKey(
                name: "FK_Cart Items_Products_ProductId",
                table: "Cart Items",
                column: "ProductId",
                principalTable: "Products",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Cart Items_Products_ProductId",
                table: "Cart Items");

            migrationBuilder.DropIndex(
                name: "IX_Cart Items_ProductId",
                table: "Cart Items");

            migrationBuilder.DropColumn(
                name: "ProductId",
                table: "Cart Items");
        }
    }
}
