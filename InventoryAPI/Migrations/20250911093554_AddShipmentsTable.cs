using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InventoryAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddShipmentsTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ArrivalDate",
                table: "Shipments");

            migrationBuilder.RenameColumn(
                name: "Supplier",
                table: "Shipments",
                newName: "ShipmentDate");

            migrationBuilder.RenameColumn(
                name: "ContainerNumber",
                table: "Shipments",
                newName: "ContainerNo");

            migrationBuilder.AddColumn<int>(
                name: "CategoryId",
                table: "Shipments",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ProductId",
                table: "Shipments",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Quantity",
                table: "Shipments",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "SupplierId",
                table: "Shipments",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Shipments_CategoryId",
                table: "Shipments",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Shipments_ProductId",
                table: "Shipments",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_Shipments_SupplierId",
                table: "Shipments",
                column: "SupplierId");

            migrationBuilder.AddForeignKey(
                name: "FK_Shipments_Categories_CategoryId",
                table: "Shipments",
                column: "CategoryId",
                principalTable: "Categories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Shipments_Products_ProductId",
                table: "Shipments",
                column: "ProductId",
                principalTable: "Products",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Shipments_Suppliers_SupplierId",
                table: "Shipments",
                column: "SupplierId",
                principalTable: "Suppliers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Shipments_Categories_CategoryId",
                table: "Shipments");

            migrationBuilder.DropForeignKey(
                name: "FK_Shipments_Products_ProductId",
                table: "Shipments");

            migrationBuilder.DropForeignKey(
                name: "FK_Shipments_Suppliers_SupplierId",
                table: "Shipments");

            migrationBuilder.DropIndex(
                name: "IX_Shipments_CategoryId",
                table: "Shipments");

            migrationBuilder.DropIndex(
                name: "IX_Shipments_ProductId",
                table: "Shipments");

            migrationBuilder.DropIndex(
                name: "IX_Shipments_SupplierId",
                table: "Shipments");

            migrationBuilder.DropColumn(
                name: "CategoryId",
                table: "Shipments");

            migrationBuilder.DropColumn(
                name: "ProductId",
                table: "Shipments");

            migrationBuilder.DropColumn(
                name: "Quantity",
                table: "Shipments");

            migrationBuilder.DropColumn(
                name: "SupplierId",
                table: "Shipments");

            migrationBuilder.RenameColumn(
                name: "ShipmentDate",
                table: "Shipments",
                newName: "Supplier");

            migrationBuilder.RenameColumn(
                name: "ContainerNo",
                table: "Shipments",
                newName: "ContainerNumber");

            migrationBuilder.AddColumn<DateTime>(
                name: "ArrivalDate",
                table: "Shipments",
                type: "TEXT",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }
    }
}
