using Virtual_Account_Management_API.VirtualAccount.Application.Models.RequestModels;
using Virtual_Account_Management_API.VirtualAccount.Application.Models.ResponseModels;
using Virtual_Account_Management_API.VirtualAccount.Domain.Entities;

namespace Virtual_Account_Management_API.VirtualAccount.Application.Services.Business_Logic.Interfaces
{
    public interface IAccountService : IVirtualAccountService
    {
        public Task<object> GetAccounts(VirtualAccountEntity request);
        Task<object> GetTransaction();
        Task<object> GetTransactions();

    }
}
