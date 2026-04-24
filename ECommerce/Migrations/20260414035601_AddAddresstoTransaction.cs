using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ECommerce.Migrations
{
    /// <inheritdoc />
    public partial class AddAddresstoTransaction : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AddressId",
                table: "Transactions",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_AddressId",
                table: "Transactions",
                column: "AddressId");

            migrationBuilder.AddForeignKey(
                name: "FK_Transactions_Address_AddressId",
                table: "Transactions",
                column: "AddressId",
                principalTable: "Address",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Transactions_Address_AddressId",
                table: "Transactions");

            migrationBuilder.DropIndex(
                name: "IX_Transactions_AddressId",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "AddressId",
                table: "Transactions");
        }
    }
}
