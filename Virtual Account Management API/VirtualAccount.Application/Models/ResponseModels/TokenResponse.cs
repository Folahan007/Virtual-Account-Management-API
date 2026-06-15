namespace Virtual_Account_Management_API.VirtualAccount.Application.Models.ResponseModels
{
    public class TokenResponse
    {
        public required string AccessToken { get; set; }
        public required string RefreshToken { get; set; }
    }
}
