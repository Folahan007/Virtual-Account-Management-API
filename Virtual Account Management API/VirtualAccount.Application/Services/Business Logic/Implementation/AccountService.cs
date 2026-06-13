using Virtual_Account_Management_API.VirtualAccount.Application.Services.Business_Logic.Interfaces;
using Virtual_Account_Management_API.VirtualAccount.Domain.Entities;

namespace Virtual_Account_Management_API.VirtualAccount.Application.Services.Business_Logic.Implementation
{
    public class AccountService : IAccountService
    {
        public AccountService()
        {

        }

        public Task<object> CreateVirtualAccount(VirtualAccountEntity request)
        {
            throw new NotImplementedException();
        }

        public Task<object> GetAccounts(VirtualAccountEntity request)
        {
            throw new NotImplementedException();

        }

        public Task<object> GetTransaction()
        {
            throw new NotImplementedException();
        }

        public Task<object> GetTransactions()
        {
            throw new NotImplementedException();
        }

        public Task<object> GetVirtualAccountDetails()
        {
            throw new NotImplementedException();
        }

        public Task<object> UpdateVirtualAccount()
        {
            throw new NotImplementedException();
        }
    }
}
