namespace Virtual_Account_Management_API.VirtualAccount.Application.DTOs.Spiderman
{
    public class LoginResponseDto
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public Data data { get; set; }
        public int StatusCode { get; set; }

        public class Data
        {
            public string Token { get; set; }
            public string RefreshToken { get; set; }
        }
    }
}
