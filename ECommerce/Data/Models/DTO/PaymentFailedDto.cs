namespace ECommerce.Data.Models.DTO
{
    public class PaymentFailedDto
    {
        public string ToEmail {  get; set; }
        public string CustomerName {  get; set; }
        public string OrderId {  get; set; }
        public decimal Amount {  get; set; }
        public DateTime FailedAt {  get; set; }
    }
}
