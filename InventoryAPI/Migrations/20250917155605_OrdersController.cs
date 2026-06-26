using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InventoryAPI.Migrations
{
    /// <inheritdoc />
    public partial class OrdersController : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CustomerId",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "IsCredit",
                table: "Orders");

            migrationBuilder.RenameColumn(
                name: "Total",
                table: "Orders",
                newName: "TotalAmount");

            migrationBuilder.AddColumn<int>(
                name: "BankAccountId",
                table: "Orders",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CreditorId",
                table: "Orders",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Notes",
                table: "Orders",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PaymentMethod",
                table: "Orders",
                type: "TEXT",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_BankAccountId",
                table: "Orders",
                column: "BankAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_CreditorId",
                table: "Orders",
                column: "CreditorId");

            migrationBuilder.AddForeignKey(
                name: "FK_Orders_BankAccounts_BankAccountId",
                table: "Orders",
                column: "BankAccountId",
                principalTable: "BankAccounts",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Orders_Creditors_CreditorId",
                table: "Orders",
                column: "CreditorId",
                principalTable: "Creditors",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Orders_BankAccounts_BankAccountId",
                table: "Orders");

            migrationBuilder.DropForeignKey(
                name: "FK_Orders_Creditors_CreditorId",
                table: "Orders");

            migrationBuilder.DropIndex(
                name: "IX_Orders_BankAccountId",
                table: "Orders");

            migrationBuilder.DropIndex(
                name: "IX_Orders_CreditorId",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "BankAccountId",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "CreditorId",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "Notes",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "PaymentMethod",
                table: "Orders");

            migrationBuilder.RenameColumn(
                name: "TotalAmount",
                table: "Orders",
                newName: "Total");

            migrationBuilder.AddColumn<int>(
                name: "CustomerId",
                table: "Orders",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "IsCredit",
                table: "Orders",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);
        }
    }
}
