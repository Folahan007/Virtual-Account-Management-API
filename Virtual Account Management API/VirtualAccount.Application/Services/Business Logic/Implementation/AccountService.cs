using Virtual_Account_Management_API.Infrastructure.Database;
using Virtual_Account_Management_API.VirtualAccount.Application.Models.RequestModels;
using Virtual_Account_Management_API.VirtualAccount.Application.Models.ResponseModels;
using Virtual_Account_Management_API.VirtualAccount.Application.Services.Business_Logic.Interfaces;
using Virtual_Account_Management_API.VirtualAccount.Application.Tools;
using Virtual_Account_Management_API.VirtualAccount.Domain.Entities;

namespace Virtual_Account_Management_API.VirtualAccount.Application.Services.Business_Logic.Implementation
{
    public class AccountService : IAccountService
    {
        private AppDbContext context;
        private ILogger logger;

        public AccountService(AppDbContext context, ILogger logger)
        {
            this.context = context;
            this.logger = logger;
        }

        public async Task<ApiResponse<VirtualAccountEntity>> GetVirtualAccountDetails(VirtualAccountRequestModel request)
        {
            var bank = context.BankDetails.FirstOrDefault(x => x.BankCode == request.BankCode);
            if (bank == null)
            {
                return ApiResponse<VirtualAccountEntity>.Failure($"Bank with code {request.BankCode} not found.");
            }
            
            var bankName = BankHelpers.GetBankName(request.BankCode);
            if (string.IsNullOrEmpty(bankName))
            {
                return ApiResponse<VirtualAccountEntity>.Failure($"Bank with code {request.BankCode} is not supported.");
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
                default:
                    if(bankName == null)
                        return ApiResponse<VirtualAccountEntity>.Failure($"Bank with code {request.BankCode} is not supported.");

                    var account = context.VirtualAccounts.FirstOrDefault(x => x.BankCode == request.BankCode && x.TerminalId == request.TerminalId && x.MerchantId == request.MerchantId);
                    if (account == null)
                    {
                        return ApiResponse<VirtualAccountEntity>.Failure($"Virtual account not found for Bank Code: {request.BankCode}, Terminal ID: {request.TerminalId}");
                    }
                    return ApiResponse<VirtualAccountEntity>.Success(account, "Virtual account details retrieved successfully.");
                    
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
