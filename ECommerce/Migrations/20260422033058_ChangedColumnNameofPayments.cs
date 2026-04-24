using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ECommerce.Migrations
{
    /// <inheritdoc />
    public partial class ChangedColumnNameofPayments : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "RazorpayPaymentId",
                table: "Payments",
                newName: "PayPalPaymentId");

            migrationBuilder.RenameColumn(
                name: "RazorpayOrderId",
                table: "Payments",
                newName: "OrderId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "PayPalPaymentId",
                table: "Payments",
                newName: "RazorpayPaymentId");

            migrationBuilder.RenameColumn(
                name: "OrderId",
                table: "Payments",
                newName: "RazorpayOrderId");
        }
    }
}
