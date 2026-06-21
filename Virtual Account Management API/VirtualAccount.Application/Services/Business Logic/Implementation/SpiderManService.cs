using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using System;
using Virtual_Account_Management_API.Infrastructure.Database;
using Virtual_Account_Management_API.VirtualAccount.Application.DTOs.Spiderman;
using Virtual_Account_Management_API.VirtualAccount.Application.Models.RequestModels;
using Virtual_Account_Management_API.VirtualAccount.Application.Models.ResponseModels;
using Virtual_Account_Management_API.VirtualAccount.Application.Services.Business_Logic.Interfaces;
using Virtual_Account_Management_API.VirtualAccount.Domain.Entities;

namespace Virtual_Account_Management_API.VirtualAccount.Application.Services.Business_Logic.Bank_Services
{
    public class SpiderManService
    {
        private readonly AppDbContext context;
        private readonly IHttpClientService httpClientService;

        public SpiderManService(AppDbContext context, IHttpClientService httpClientService)
        {
            this.context = context;
            this.httpClientService = httpClientService;
        }

        public async Task<ApiResponse<VirtualAccountResponseModel>> GetVirtualAccountDetails(VirtualAccountRequestModel request)
        {
            try
            {
                var virtualAccount = await context.VirtualAccounts.FirstOrDefaultAsync(x => x.BankCode == request.BankCode && x.TerminalId == request.TerminalId && x.MerchantId == request.MerchantId);
                if (virtualAccount == null)
                {
                    return ApiResponse<VirtualAccountResponseModel>.Failure($"Virtual account details for Bank Code: {request.BankCode} not found.", StatusCodes.Status404NotFound);
                }

                if (!virtualAccount.IsUsed)
                {
                    var bank = context.BankDetails.Include(x => x.BankEndPoints).FirstOrDefault(x => x.BankCode == request.BankCode);
                    if (bank == null)
                    {
                        return ApiResponse<VirtualAccountResponseModel>.Failure($"Bank details for Bank Code: {request.BankCode} not found.", StatusCodes.Status404NotFound);
                    }

                    var url = bank?.BankEndPoints.FirstOrDefault(x => x.Type == "BaseUrl")?.EndPoint;
                    if (string.IsNullOrWhiteSpace(url))
                    {
                        throw new InvalidOperationException("BaseUrl endpoint not configured.");
                    }

                    var getUrl = $"{url}/api/Account/get-virtual-account";

                    var payload = new
                    {
                        AccountId = request.TerminalId,
                        MerchantId = request.MerchantId,
                    };

                    var response = await httpClientService.SendAsync<object, GetAccountResponseDto>(HttpMethod.Post, getUrl, payload);
                    if (response == null || !response.IsSuccess)
                    {
                        if(virtualAccount.ShouldCreate)
                        {
                            var createResponse = await CreateVirtualAccount(url, bank,
                                request.TerminalId, request.MerchantId, virtualAccount.AccountName, virtualAccount.AccountType, virtualAccount);
                            if (createResponse == null)
                                return ApiResponse<VirtualAccountResponseModel>.Failure($"Failed to create virtual account", StatusCodes.Status400BadRequest);

                            virtualAccount.IsUsed = true;
                            return ApiResponse<VirtualAccountResponseModel>.Success(createResponse, "Virtual account created successfully.");
                        }
                        return ApiResponse<VirtualAccountResponseModel>.Failure($"Failed to retrieve virtual account", StatusCodes.Status400BadRequest);
                    }

                    //Continue from here to update the virtual account details in the database
                   // virtualAccount.AccountName = response.data.AccountName;
                    virtualAccount.AccountNumber = response.data.AccountNumber;
                    //virtualAccount.AccountType = response.data.AccountType;
                    virtualAccount.ResponseMessage = response.Message;
                    virtualAccount.ResponseCode = response.data.ResponseCode;
                    virtualAccount.IsSuccessful = response.data.IsSuccessful;
                    virtualAccount.Status = "Active";
                    virtualAccount.IsUsed = true;
                    virtualAccount.Time = DateTime.UtcNow;

                    await context.SaveChangesAsync();
                }

                var responseModel = virtualAccount.VirtualAccountResponse();

                return ApiResponse<VirtualAccountResponseModel>.Success(responseModel, "Virtual account details retrieved successfully.");


            }
            catch (Exception ex)
            {
                //logger.LogError(ex, "Error retrieving virtual account details for Fadipe.");
                return ApiResponse<VirtualAccountResponseModel>.Failure("An error occurred while retrieving virtual account details. Please try again later.");
            }
        }

        public async Task<VirtualAccountResponseModel> CreateVirtualAccount(string createUrl, BankDetails bank,
            string accountId, string merchantId, string accountName, string accountType, VirtualAccountEntity virtualAccount)
        {
            try
            {

                var url = $"{createUrl}/api/Account/generate-virtual-account";

                var payload = new
                {
                    AccountId = accountId,
                    MerchantId = merchantId,
                    AccountName = accountName,
                    AccountType = accountType
                };

                var response = await httpClientService.SendAsync<object, CreateAccountResponseDto>(HttpMethod.Post, url, payload);
                if (response == null || !response.IsSuccess)
                {
                    return null;
                }

                var newVirtualAccount = new VirtualAccountEntity
                {
                    BankCode = bank.BankCode,
                    TerminalId = response.data.AccountId,
                    MerchantId = response.data.MerchantReference,
                    AccountNumber = response.data.AccountNumber,
                    AccountName = response.data.AccountName,
                    Status = response.data.Status,
                    BankName = bank.BankName,
                    IsSuccessful = response.data.IsSuccessful,
                    ResponseCode = response.data.ResponseCode,
                    ResponseMessage = response.data.ResponseMessage,
                    AccountType = response.data.AccountType
                };

                context.VirtualAccounts.Add(newVirtualAccount);
                await context.SaveChangesAsync();

                var responseModel = virtualAccount.VirtualAccountResponse();
                return responseModel;
            }


            catch (Exception ex)
            {
                return null;
            }

        }
    }
}
