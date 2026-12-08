using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SalesDatabase.Migrations;

/// <inheritdoc />
public partial class _20261208162459_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Customers",
            columns: table => new
            {
                customerId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                creditCardNumber = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Customers", x => x.customerId);
            });

        migrationBuilder.CreateTable(
            name: "Products",
            columns: table => new
            {
                productId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                quantity = table.Column<int>(type: "int", nullable: false),
                price = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Products", x => x.productId);
            });

        migrationBuilder.CreateTable(
            name: "Stores",
            columns: table => new
            {
                storeId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                name = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Stores", x => x.storeId);
            });

        migrationBuilder.CreateTable(
            name: "Sales",
            columns: table => new
            {
                saleId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                date = table.Column<DateTime>(type: "datetime2", nullable: false),
                productId = table.Column<int>(type: "int", nullable: false),
                customerId = table.Column<int>(type: "int", nullable: false),
                storeId = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Sales", x => x.saleId);
                table.ForeignKey(
                    name: "FK_Sales_Customers_customerId",
                    column: x => x.customerId,
                    principalTable: "Customers",
                    principalColumn: "customerId",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_Sales_Products_productId",
                    column: x => x.productId,
                    principalTable: "Products",
                    principalColumn: "productId",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_Sales_Stores_storeId",
                    column: x => x.storeId,
                    principalTable: "Stores",
                    principalColumn: "storeId",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Sales_customerId",
            table: "Sales",
            column: "customerId");

        migrationBuilder.CreateIndex(
            name: "IX_Sales_productId",
            table: "Sales",
            column: "productId");

        migrationBuilder.CreateIndex(
            name: "IX_Sales_storeId",
            table: "Sales",
            column: "storeId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Sales");

        migrationBuilder.DropTable(
            name: "Customers");

        migrationBuilder.DropTable(
            name: "Products");

        migrationBuilder.DropTable(
            name: "Stores");
    }
}
