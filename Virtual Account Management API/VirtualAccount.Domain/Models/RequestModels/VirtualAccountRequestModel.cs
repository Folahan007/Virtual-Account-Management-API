namespace Virtual_Account_Management_API.VirtualAccount.Domain.Models.RequestModels
{
    public class VirtualAccountRequestModel
    {
        public string BankCode { get; set; }
        public string TerminalId { get; set; }
        public string MerchantId { get; set; }
        public string AccountName { get; set; }
        public string SourceChannel { get; set; }
        public string VirtualAccountType { get; set; }
        public decimal Amount { get; set; }
    }
}
