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

        public async Task<ApiResponse<VirtualAccountResponseModel>> GetVirtualAccountDetails(VirtualAccountRequestModel request)
        {            
            var bankName = BankHelpers.GetBankName(request.BankCode);
            if (string.IsNullOrEmpty(bankName))
            {
                return ApiResponse<VirtualAccountResponseModel>.Failure($"Bank with code {request.BankCode} is not supported.");
            }

            switch(bankName)
            {
                case "Access":
                {
                    return null;
                }
                case "GTB":
                {
                    return null;
                }

                case "Web":
                {
                    return await spiderService.GetVirtualAccountDetails(request);
                }
                default:
                    return ApiResponse<VirtualAccountResponseModel>.Failure($"Bank with code {request.BankCode} is not supported.");
            }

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

        public Task<object> UpdateVirtualAccount()
        {
            throw new NotImplementedException();
        }

        
    }
}
