using ClosedXML.Excel;
using ECommerce.Data.Models;
using ECommerce.Data.Models.Enums;
using ECommerce.Repository.Interfaces;
using ECommerce.Services.Interface;

namespace ECommerce.Services
{
    public class AdminService : IAdminService
    {
        private readonly IunitOfWork _unit;

        public AdminService(IunitOfWork unit)
        {
            _unit = unit;
        }

        public async Task<List<Account>> GetAllAccounts()
        {
            return await _unit.Accounts.GetAllAsync();
        }

        public async Task<List<User>> GetAllUsers()
        {
            return await _unit.Users.GetAllAsync();
        }

        public async Task<List<Transaction>> GetAllTransactions()
        {
            return await _unit.Transactions.GetAllAsync();
        }

        public async Task<byte[]> ExportTransactions()
        {
            var transactions = await _unit.Transactions.GetAllAsync();

            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Transactions");

            worksheet.Cell(1, 1).Value = "TransactionId";
            worksheet.Cell(1, 2).Value = "AccountId";
            worksheet.Cell(1, 3).Value = "Amount";
            worksheet.Cell(1, 4).Value = "Status";
            worksheet.Cell(1, 5).Value = "Date";

            int row = 2;

            foreach (var txn in transactions)
            {
                worksheet.Cell(row, 1).Value = txn.Id;
                worksheet.Cell(row, 2).Value = txn.AccountId;
                worksheet.Cell(row, 3).Value = txn.TotalAmount;
                worksheet.Cell(row, 4).Value = txn.Status.ToString();
                worksheet.Cell(row, 5).Value = txn.CreatedAt;

                row++;
            }

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);

            return stream.ToArray();
        }
        public async Task DeleteUserAsync(int userId)
        {
            var user = await _unit.Users.GetByIdAsync(userId);

            if (user == null)
                throw new Exception("User not found.");

            if (user.Role == PlatformRole.Admin)
                throw new Exception("Cannot delete a Platform Admin.");

            _unit.Users.Remove(user);
            await _unit.SaveChangesAsync();
        }





    }
}
