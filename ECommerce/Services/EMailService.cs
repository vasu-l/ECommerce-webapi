using ECommerce.Data.Models.DTO;
using ECommerce.Services.Interface;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using ECommerce.Constants;

namespace ECommerce.Services
{
    public class EMailService : IEmailService
    {
        private readonly IConfiguration _config;

        public EMailService(IConfiguration config)
        {
            _config = config;
        }

        public async Task SendInvoiceAsync(InvoiceDto invoice)
        {
            var message = new MimeMessage();

            message.From.Add(new MailboxAddress(
                _config["Email:FromName"],
                _config["Email:Username"]));

            message.To.Add(new MailboxAddress(
                invoice.CustomerName,
                invoice.ToEmail));

            message.Subject = $"{EMailConstants.InvoiceSubjectPrefix}{invoice.TransactionId}";
            message.Body = new TextPart(EMailConstants.Html)
            {
                Text = BuildInvoiceHtml(invoice)
            };

            using var smtp = new SmtpClient();
            await smtp.ConnectAsync(
                _config["Email:Host"],
                int.Parse(_config["Email:Port"]!),
                SecureSocketOptions.StartTls);

            await smtp.AuthenticateAsync(
                _config["Email:Username"],
                _config["Email:Password"]
                );

            await smtp.SendAsync(message);
            await smtp.DisconnectAsync(true);
        }

        private string BuildInvoiceHtml(InvoiceDto invoice)
        {
            var items = string.Join("", invoice.Items.Select(i => $@"
                <tr>
                    <td style='padding:8px;border:1px solid #ddd'>{i.ProductName}</td>
                    <td style='padding:8px;border:1px solid #ddd;text-align:center'>{i.Quantity}</td>
                    <td style='padding:8px;border:1px solid #ddd;text-align:right'>₹{i.Price:F2}</td>
                    <td style='padding:8px;border:1px solid #ddd;text-align:right'>₹{i.Subtotal:F2}</td>
                </tr>
            "));

            return $@"
                <div style='font-family:Arial,sans-serif;max-width:600px;margin:auto;padding:20px'>
                    <div style='background:#1D9E75;padding:20px;border-radius:8px;margin-bottom:20px'>
                        <h2 style='color:white;margin:0'>Order Placed Successfully!</h2>
                        <p style='color:#E1F5EE;margin:5px 0 0'>Thank you for your purchase</p>
                    </div>

                    <p>Hi <b>{invoice.CustomerName}</b>, your order has been confirmed.</p>

                    <div style='background:#f9f9f9;padding:15px;border-radius:8px;margin:20px 0'>
                        <h3 style='margin-top:0'>Order Details</h3>
                        <p><b>Transaction ID:</b> #{invoice.TransactionId}</p>
                        <p><b>Order ID:</b> {invoice.OrderId}</p>
                        <p><b>Date:</b> {invoice.OrderDate:dd MMM yyyy HH:mm}</p>
                        <p><b>Estimated Delivey:</b> {invoice.EstimatedDeliveryDate:dd MMM yyyy}</p>

                        <p><b>Total:</b> ₹{invoice.TotalAmount:F2}</p>
                    </div>

                    <div style='background:#f9f9f9;padding:15px;border-radius:8px;margin:20px 0'>
                        <h3 style='margin-top:0'>Delivery Address</h3>
                        <p>{invoice.Street}, {invoice.City}</p>
                        <p>{invoice.State} - {invoice.PinCode}</p>
                        <p>{invoice.Country}</p>
                    </div>

                    <h3>Items Ordered</h3>
                    <table style='width:100%;border-collapse:collapse'>
                        <thead>
                            <tr style='background:#1D9E75;color:white'>
                                <th style='padding:8px;text-align:left'>Product</th>
                                <th style='padding:8px;text-align:center'>Qty</th>
                                <th style='padding:8px;text-align:right'>Price</th>
                                <th style='padding:8px;text-align:right'>Subtotal</th>
                            </tr>
                        </thead>
                        <tbody>{items}</tbody>
                    </table>

                    <div style='text-align:right;margin-top:15px;padding:15px;background:#f9f9f9;border-radius:8px'>
                        <h3 style='margin:0'>Total: ₹{invoice.TotalAmount:F2}</h3>
                    </div>

                    <p style='color:#888;font-size:12px;margin-top:30px;text-align:center'>
                        Thank you for shopping with us!
                    </p>
                </div>
            ";
        }
        // EmailService.cs
        public async Task SendAdminRoleEmailAsync(AdminRoleEmailDto dto)
        {
            var message = new MimeMessage();

            message.From.Add(new MailboxAddress(_config["Email:FromName"],
                _config["Email:Username"]));
            
            message.To.Add(new MailboxAddress(dto.CustomerName, dto.ToEmail));
            message.Subject = dto.IsApproved
                ? EMailConstants.AdminApprovedSubject
                : EMailConstants.AdminRejectedSubject;

            message.Body = new TextPart("html")
            {
                Text = dto.IsApproved ? $@"
            <div style='font-family:Arial,sans-serif;max-width:600px;margin:auto;padding:20px'>
                <div style='background:#1D9E75;padding:20px;border-radius:8px'>
                    <h2 style='color:white;margin:0'>Congratulations!</h2>
                </div>
                <p>Hi <b>{dto.CustomerName}</b>,</p>
                <p>Your request to become a Platform Admin has been <b>approved</b>!</p>
                <p>You can now login and access the admin dashboard.</p>
            </div>"
                : $@"
            <div style='font-family:Arial,sans-serif;max-width:600px;margin:auto;padding:20px'>
                <div style='background:#E24B4A;padding:20px;border-radius:8px'>
                    <h2 style='color:white;margin:0'>Request Not Approved</h2>
                </div>
                <p>Hi <b>{dto.CustomerName}</b>,</p>
                <p>Your request to become a Platform Admin has been <b>rejected</b>.</p>
                <p><b>Reason:</b> {dto.RejectionReason}</p>
            </div>"
            };

            using var smtp = new SmtpClient();
            await smtp.ConnectAsync(_config["Email:Host"], int.Parse(_config["Email:Port"]!), SecureSocketOptions.StartTls);
            await smtp.AuthenticateAsync(_config["Email:Username"], _config["Email:Password"]);
            await smtp.SendAsync(message);
            await smtp.DisconnectAsync(true);
        }

        public async Task SendPaymentFailedAsync(PaymentFailedDto paymentFailed)
        {
            var message = new MimeMessage();

            message.From.Add(new MailboxAddress(
                _config["Email:FromName"],
                _config["Email:Username"]));

            message.To.Add(new MailboxAddress(
                paymentFailed.CustomerName,
                paymentFailed.ToEmail));

            message.Subject = EMailConstants.PaymentFailedSubject;

            message.Body = new TextPart("html")
            {
                Text = BuildPaymentFailedHtml(paymentFailed)
            };

            using var smtp = new SmtpClient();
            await smtp.ConnectAsync(_config["Email:Host"], int.Parse(_config["Email:Port"]!), SecureSocketOptions.StartTls);
            await smtp.AuthenticateAsync(_config["Email:Username"], _config["Email:Password"]);
            await smtp.SendAsync(message);
            await smtp.DisconnectAsync(true);
        }

        private string BuildPaymentFailedHtml(PaymentFailedDto paymentFailed)
        {
            return $@"
                <div style='font-family:Arial,sans-serif;max-width:600px;margin:auto;padding:20px'>
                    <div style='background:#E24B4A;padding:20px;border-radius:8px;margin-bottom:20px'>
                        <h2 style='color:white;margin:0'>Payment Failed</h2>
                        <p style='color:#FCEBEB;margin:5px 0 0'>We were unable to process your payment</p>
                    </div>

                    <p>Hi <b>{paymentFailed.CustomerName}</b>,</p>
                    <p>Unfortunately your payment could not be processed. Please retry your order.</p>

                    <div style='background:#f9f9f9;padding:15px;border-radius:8px;margin:20px 0'>
                        <h3 style='margin-top:0'>Payment Details</h3>
                        <p><b>Order ID:</b> {paymentFailed.OrderId}</p>
                        <p><b>Amount:</b> ${paymentFailed.Amount:F2}</p>
                        <p><b>Failed At:</b> {paymentFailed.FailedAt:dd MMM yyyy HH:mm}</p>
                    </div>

                    <div style='background:#FFF3CD;padding:15px;border-radius:8px;margin:20px 0;border-left:4px solid #E24B4A'>
                        <p style='margin:0'><b>What to do next?</b></p>
                        <ul style='margin:8px 0 0'>
                            <li>Check your card details and try again</li>
                            <li>Make sure your card has sufficient funds</li>
                            <li>Contact your bank if the issue persists</li>
                        </ul>
                    </div>

                    <p style='color:#888;font-size:12px;margin-top:30px;text-align:center'>
                        If you need help, please contact our support team.
                    </p>
                </div>
            ";
        }

    }

}
