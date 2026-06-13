using System.ComponentModel.DataAnnotations;

namespace Virtual_Account_Management_API.VirtualAccount.Domain.Entities
{
    public class VirtualAccountEntity
    {
        [Key] public long Id { get; set; }
        [StringLength(10)] public string? Account { get; set; }
        [StringLength(255)] public string? AccountName { get; set; }
        [StringLength(5)] public string? BankCode { get; set; }
        [StringLength(100)] public string? BankName { get; set; }
        public DateTime Time { get; set; }
        [StringLength(50)] public string? MerchantId { get; set; }
        [StringLength(50)] public string? TerminalId { get; set; }
        [StringLength(100)] public string? ResponseCode { get; set; }
        public bool IsUsed { get; set; }
    }
}
