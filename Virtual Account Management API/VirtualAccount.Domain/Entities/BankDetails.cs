using System.ComponentModel.DataAnnotations;

namespace Virtual_Account_Management_API.VirtualAccount.Domain.Entities
{
    public class BankDetails
    {
        [StringLength(100)]
        [Key] public string BankCode { get; set; }
        public String BankName { get; set; }
        public string Secret { get; set; }
        public string CallbackSecret { get; set; }
        public string CallbackClientId { get; set; }
        [StringLength(255)] public string ClientId { get; set; }
        public ICollection<BankEndPoint> BankEndPoints { get; set; }
    }
}
