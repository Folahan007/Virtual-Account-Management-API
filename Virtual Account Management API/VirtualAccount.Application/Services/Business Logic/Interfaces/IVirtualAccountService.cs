using Virtual_Account_Management_API.VirtualAccount.Domain.Entities;

namespace Virtual_Account_Management_API.VirtualAccount.Application.Services.Business_Logic.Interfaces
{
    public interface IVirtualAccountService
    {
        Task<object> CreateVirtualAccount(VirtualAccountEntity request);
        Task<object> GetVirtualAccountDetails();
        Task<object> UpdateVirtualAccount();
    }
}
