namespace Virtual_Account_Management_API.VirtualAccount.Application.Models.RequestModels
{
    public class RefreshTokenRequestModel
    {
        public Guid id { get; set; }
        public required string RefreshToken { get; set; }
    }
}
