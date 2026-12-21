using Virtual_Account_Management_API.Infrastructure.Database;
using Virtual_Account_Management_API.VirtualAccount.Application.Models.RequestModels;
using Virtual_Account_Management_API.VirtualAccount.Application.Models.ResponseModels;
using Virtual_Account_Management_API.VirtualAccount.Application.Services.Business_Logic.Bank_Services;
using Virtual_Account_Management_API.VirtualAccount.Application.Services.Business_Logic.Interfaces;
using Virtual_Account_Management_API.VirtualAccount.Application.Tools;
using Virtual_Account_Management_API.VirtualAccount.Domain.Entities;

namespace Virtual_Account_Management_API.VirtualAccount.Application.Services.Business_Logic.Implementation
{
    public class AccountService : IAccountService //Next up: I want to set up HTTP requests
    {
        private AppDbContext context;
       private SpiderManService spiderService;

        public AccountService(SpiderManService spiderService, AppDbContext context /*, ILogger logger*/)
        {
            this.context = context;
            this.spiderService = spiderService;
        }

        public async Task<ApiResponse<MerchantAccountResponseModel>> GetMerchantAccountDetails(MerchantAccountRequestModel request)
        {            
            var bankName = BankHelpers.GetBankName(request.BankCode);
            if (string.IsNullOrEmpty(bankName))
            {
                return ApiResponse<MerchantAccountResponseModel>.Failure($"Bank with code {request.BankCode} is not supported.");
            }
            return null;
        }

        public Task<object> GetAccounts()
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

        public Task<object> UpdateVirtualAccount()
        {
            throw new NotImplementedException();
        }

        
    }
}
