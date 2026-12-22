using System.Text.Json.Serialization;

namespace Virtual_Account_Management_API.VirtualAccount.Application.Models.ResponseModels
{
    public class MerchantAccountResponseModel
    {
        public string BankCode { get; set; }
        public string TerminalId { get; set; }
        public string MerchantId { get; set; }
        public string AccountNumber { get; set; }
        public string AccountName { get; set; }
        public bool? IsSuccessful { get; set; }
        public string ResponseCode { get; set; }
        public string ResponseMessage { get; set; }
        public string AccountType { get; set; }
        public string AccountStatus { get; set; }

    }
}