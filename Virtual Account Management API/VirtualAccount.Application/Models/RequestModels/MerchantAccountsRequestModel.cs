namespace Virtual_Account_Management_API.VirtualAccount.Application.Models.RequestModels
{
    public class MerchantAccountsRequestModel
    {
        public string? BankCode { get; set; }
        public string? TerminalId { get; set; }
        public string? AccountNumber { get; set; }
        public string? MerchantName { get; set; }
        public int pageIndex { get; set; } = 1;
        public int pageSize { get; set; } = 10;
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
}
