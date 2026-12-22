namespace Virtual_Account_Management_API.VirtualAccount.Application.Models.RequestModels
{
    public class MerchantAccountRequestModel
    {
        public string BankCode { get; set; }
        public string TerminalId { get; set; }
        public string MerchantId { get; set; }
        public string? MerchantName { get; set;}

    }
}
