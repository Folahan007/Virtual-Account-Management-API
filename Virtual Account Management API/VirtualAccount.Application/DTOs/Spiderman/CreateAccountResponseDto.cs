namespace Virtual_Account_Management_API.VirtualAccount.Application.DTOs.Spiderman
{
    public class CreateAccountResponseDto
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public Data data { get; set; }
        public int StatusCode { get; set; }

        public class Data
        {
            public string BankCode { get; set; }
            public string AccountId { get; set; }
            public string MerchantReference { get; set; }
            public string AccountNumber { get; set; }
            public string AccountName { get; set; }
            public string Status { get; set; }
            public string BankName { get; set; }
            public bool IsSuccessful { get; set; }
            public string ResponseCode { get; set; }
            public string ResponseMessage { get; set; }
            public string AccountType { get; set; }
        }
    }
}

    