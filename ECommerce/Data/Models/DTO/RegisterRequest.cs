using ECommerce.Data.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace ECommerce.Data.Models.DTO
{
    public class RegisterRequest
    {
        
        public string Email {  get; set; }

        public string Password { get; set; }

        public string AccountName { get; set; }

        public string PhoneNumber {  get; set; }

        public AccountRole Role {  get; set; }

    }
}
