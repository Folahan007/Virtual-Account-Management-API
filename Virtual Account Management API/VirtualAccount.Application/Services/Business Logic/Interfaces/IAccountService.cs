using Virtual_Account_Management_API.VirtualAccount.Application.Models.RequestModels;
using Virtual_Account_Management_API.VirtualAccount.Application.Models.ResponseModels;
using Virtual_Account_Management_API.VirtualAccount.Domain.Entities;

namespace Virtual_Account_Management_API.VirtualAccount.Application.Services.Business_Logic.Interfaces
{
    public interface IAccountService : IVirtualAccountService
    {
        Task<ApiResponse<List<MerchantAccountResponseModel>>> GetAccounts(MerchantAccountsRequestModel request);
        Task<object> GetTransaction();
        Task<object> GetTransactions();
        Task<object> UpdateVirtualAccount();

    }
}
