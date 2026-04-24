namespace ECommerce.Data.Models.DTO
{
    public class TransactionFilterDto
    {
        public string? Status { get; set; }

        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }

        public decimal? MinAmount { get; set; }
        public decimal? MaxAmount { get; set; }

        public string? SortBy { get; set; }
    }
}
