using Microsoft.EntityFrameworkCore;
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
        private AppDbContext dbContext;
        private ISpiderService spiderService;

        public AccountService(ISpiderService spiderService, AppDbContext context /*, ILogger logger*/)
        {
            dbContext = context;
            this.spiderService = spiderService;
        }

        public async Task<ApiResponse<MerchantAccountResponseModel>> GetMerchantAccountDetails(MerchantAccountRequestModel request)
        {            
            var bankName = BankHelpers.GetBankName(request.BankCode);
            if (string.IsNullOrEmpty(bankName))
            {
                return ApiResponse<MerchantAccountResponseModel>.Failure($"Bank with code {request.BankCode} is not supported.");
            }

            switch(bankName)
            {
                case "Web":
                    return await spiderService.GetMerchantAccountDetails(request);
            }
            return null;
        }

        public async Task<ApiResponse<List<MerchantAccountResponseModel>>> GetAccounts(MerchantAccountsRequestModel request)
        {
            var query = dbContext.MerchantAccounts.AsQueryable();

            if (!string.IsNullOrWhiteSpace(request.BankCode))
                query = query.Where(a => a.BankCode == request.BankCode);

            if (!string.IsNullOrWhiteSpace(request.TerminalId))
                query = query.Where(a => a.TerminalId == request.TerminalId);

            if (!string.IsNullOrWhiteSpace(request.AccountNumber))
                query = query.Where(a => a.AccountNumber == request.AccountNumber);

            if (request.StartDate.HasValue)
                query = query.Where(a => a.CreatedDate >= request.StartDate.Value);

            if (request.EndDate.HasValue)
                query = query.Where(a => a.CreatedDate <= request.EndDate.Value);

            var totalCount = await query.CountAsync();

            var items = await query
                .Skip((request.pageIndex - 1) * request.pageSize)
                .Take(request.pageSize)
                .Select(x => new MerchantAccountResponseModel
                {
                    BankCode = x.BankCode,
                    TerminalId = x.TerminalId,
                    AccountNumber = x.AccountNumber,
                    AccountName = x.AccountName,
                    IsSuccessful = x.IsSuccessful,
                    ResponseCode = x.ResponseCode,
                    ResponseMessage = x.ResponseMessage,
                    AccountType = x.AccountType,
                    AccountStatus = x.Status
                })
                .ToListAsync();

            return ApiResponse<List<MerchantAccountResponseModel>>.Success(items, "Accounts retrieved successfully.", totalCount);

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
