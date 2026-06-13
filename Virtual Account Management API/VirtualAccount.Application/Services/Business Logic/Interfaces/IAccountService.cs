using Virtual_Account_Management_API.VirtualAccount.Domain.Entities;

namespace Virtual_Account_Management_API.VirtualAccount.Application.Services.Business_Logic.Interfaces
{
    public interface IAccountService : IVirtualAccountService
    {
        Task<object> GetAccounts(VirtualAccountEntity request);
        Task<object> GetTransaction();
        Task<object> GetTransactions();

    }
}
