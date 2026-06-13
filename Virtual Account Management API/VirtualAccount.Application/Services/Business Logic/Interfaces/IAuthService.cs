using Virtual_Account_Management_API.VirtualAccount.Domain.Entities;
using Virtual_Account_Management_API.VirtualAccount.Domain.Models.RequestModels;
using Virtual_Account_Management_API.VirtualAccount.Domain.Models.ResponseModels;

namespace Virtual_Account_Management_API.VirtualAccount.Application.Services.Business_Logic.Interfaces
{
    public interface IAuthService
    {
        Task<object> Register(UserRequestModel request);
        Task<TokenResponse> Login(UserRequestModel request);


    }
}
