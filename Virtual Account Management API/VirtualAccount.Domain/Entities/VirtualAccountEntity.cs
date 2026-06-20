using Microsoft.Identity.Client;
using System.ComponentModel.DataAnnotations;
using Virtual_Account_Management_API.VirtualAccount.Application.Models.ResponseModels;

namespace Virtual_Account_Management_API.VirtualAccount.Domain.Entities
{
    public class VirtualAccountEntity
    {
        [Key] public long Id { get; set; }
        [StringLength(20)] public string? AccountNumber { get; set; }
        [StringLength(255)] public string? AccountName { get; set; }
        [StringLength(5)] public string BankCode { get; set; }
        [StringLength(100)] public string BankName { get; set; }
        public DateTime Time { get; set; }
        [StringLength(50)] public string MerchantId { get; set; }
        [StringLength(50)] public string TerminalId { get; set; }
        [StringLength(100)] public string? ResponseCode { get; set; }
        [StringLength(255)] public string? ResponseMessage { get; set; }
        [StringLength(10)] public string? AccountType { get; set; }
        public bool? IsSuccessful { get; set; }
        public bool IsUsed { get; set; }

        public VirtualAccountResponseModel VirtualAccountResponse()
        {
            return new VirtualAccountResponseModel
            {
                AccountName = AccountName,
                BankCode = BankCode,
                AccountNumber = AccountNumber,
                ResponseCode = "00",
                AccountType = AccountType,
                ResponseMessage = ResponseMessage,
                MerchantId = MerchantId,
                TerminalId = TerminalId,
                IsSuccessful = true,
            };
        }
    }
}
