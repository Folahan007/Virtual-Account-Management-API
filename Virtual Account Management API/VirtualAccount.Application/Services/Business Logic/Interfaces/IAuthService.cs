using Microsoft.AspNetCore.Mvc;
using Virtual_Account_Management_API.VirtualAccount.Application.Models.RequestModels;
using Virtual_Account_Management_API.VirtualAccount.Application.Models.ResponseModels;
using Virtual_Account_Management_API.VirtualAccount.Domain.Entities;

namespace Virtual_Account_Management_API.VirtualAccount.Application.Services.Business_Logic.Interfaces
{
    public interface IAuthService
    {
        Task<ApiResponse<string>> Register(UserRequestModel request);
        Task<ApiResponse<TokenResponse>> Login(UserRequestModel request);
        Task<ApiResponse<TokenResponse>> RefreshToken(RefreshTokenRequestModel request);
    }
}
