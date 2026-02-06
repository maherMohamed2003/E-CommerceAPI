using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace E_CommerceApi.Migrations
{
    /// <inheritdoc />
    public partial class UpdateCartItem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Cart Items_Users_UserId",
                table: "Cart Items");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Cart Items",
                table: "Cart Items");

            migrationBuilder.DropIndex(
                name: "IX_Cart Items_ProductId",
                table: "Cart Items");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "Cart Items");

            migrationBuilder.AddColumn<decimal>(
                name: "UnitPrice",
                table: "Cart Items",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Cart Items",
                table: "Cart Items",
                columns: new[] { "ProductId", "CartId" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Cart Items",
                table: "Cart Items");

            migrationBuilder.DropColumn(
                name: "UnitPrice",
                table: "Cart Items");

            migrationBuilder.AddColumn<int>(
                name: "UserId",
                table: "Cart Items",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Cart Items",
                table: "Cart Items",
                columns: new[] { "UserId", "CartId" });

            migrationBuilder.CreateIndex(
                name: "IX_Cart Items_ProductId",
                table: "Cart Items",
                column: "ProductId");

            migrationBuilder.AddForeignKey(
                name: "FK_Cart Items_Users_UserId",
                table: "Cart Items",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
