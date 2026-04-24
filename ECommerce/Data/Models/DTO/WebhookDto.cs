namespace ECommerce.Data.Models.DTO
{
    public class RazorpayWebhookPayload
    {
        public string? @event { get; set; }
        public RazorpayWebhookPayloadData? payload { get; set; }
    }

    public class RazorpayWebhookPayloadData
    {
        public RazorpayPaymentEntity? payment { get; set; }
    }

    public class RazorpayPaymentEntity
    {
        public RazorpayPaymentItem? entity { get; set; }
    }

    public class RazorpayPaymentItem
    {
        public string? id { get; set; }           // pay_xxx
        public string? order_id { get; set; }     // order_xxx — matches Payment.RazorpayOrderId
        public string? status { get; set; }       // captured
        public long amount { get; set; }          // in paise, divide by 100 for rupees
        public string? email { get; set; }
        public Dictionary<string, string>? notes { get; set; }  // must contain account_id
    }

    // ── Xero webhook ─────────────────────────────────────────────────────────

    public class XeroWebhookPayload
    {
        public List<XeroWebhookEvent>? events { get; set; }
        public string? entropy { get; set; }
    }

    public class XeroWebhookEvent
    {
        public string? resourceId { get; set; }    // XeroInvoiceId
        public string? eventType { get; set; }     // UPDATE
        public string? eventCategory { get; set; } // INVOICE
        public string? tenantId { get; set; }
        
    }
}
