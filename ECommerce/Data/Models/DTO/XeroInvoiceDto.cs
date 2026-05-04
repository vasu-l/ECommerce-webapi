namespace ECommerce.Data.Models.DTO
{
    public class XeroInvoiceDto
    {
        public string InvoiceID { get; set; }
        public bool HasErrors { get; set; }
        public List<XeroValidationErrorDto> ValidationErrors { get; set; } = new();
    }

    public class XeroInvoicesResponse
    {
        public List<XeroInvoiceDto> Invoices { get; set; } = new();
    }

    public class XeroValidationErrorDto
    {
        public string Message { get; set; }
    }
}
