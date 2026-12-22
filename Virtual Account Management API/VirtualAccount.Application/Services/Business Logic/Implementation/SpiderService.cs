using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using System;
using System.Reflection.Metadata;
using Virtual_Account_Management_API.Infrastructure.Database;
using Virtual_Account_Management_API.VirtualAccount.Application.DTOs.Spiderman;
using Virtual_Account_Management_API.VirtualAccount.Application.Models.RequestModels;
using Virtual_Account_Management_API.VirtualAccount.Application.Models.ResponseModels;
using Virtual_Account_Management_API.VirtualAccount.Application.Services.Business_Logic.Interfaces;
using Virtual_Account_Management_API.VirtualAccount.Application.Tools;
using Virtual_Account_Management_API.VirtualAccount.Domain.Entities;

namespace Virtual_Account_Management_API.VirtualAccount.Application.Services.Business_Logic.Bank_Services
{
    public class SpiderService : ISpiderService
    {
        private readonly AppDbContext context;
        private readonly IHttpClientService httpClientService;

        public SpiderService(AppDbContext context, IHttpClientService httpClientService)
        {
            this.context = context;
            this.httpClientService = httpClientService;
        }

        public async Task<string> Login(string baseUrl)
        {
            var payload = new
            {
                Username = "peterparker@twiwf.com", // use bank.client
                Password = "Temp@1234"
            };

            var url = $"{baseUrl}/api/Auth/login";
            var response = await httpClientService.SendAsync<Object, LoginResponseDto>(HttpMethod.Post, url, payload);

            return response.data.Token ?? string.Empty;

        }

        public async Task<ApiResponse<MerchantAccountResponseModel>> GetMerchantAccountDetails(MerchantAccountRequestModel request)
        {
            try
            {
                var virtualAccount = await context.MerchantAccounts.FirstOrDefaultAsync(x => x.BankCode == request.BankCode && x.TerminalId == request.TerminalId && x.MerchantId == request.MerchantId);
                if (virtualAccount == null)
                {
                    return ApiResponse<MerchantAccountResponseModel>.Failure($"Virtual account details for Bank Code: {request.BankCode} not found.", StatusCodes.Status404NotFound);
                }

                if (!virtualAccount.IsUsed)
                {
                    var bank = context.BankDetails.Include(x => x.BankEndPoints).FirstOrDefault(x => x.BankCode == request.BankCode);
                    if (bank == null)
                    {
                        return ApiResponse<MerchantAccountResponseModel>.Failure($"Bank details for Bank Code: {request.BankCode} not found.", StatusCodes.Status404NotFound);
                    }

                    var url = bank?.BankEndPoints.FirstOrDefault(x => x.Type == "BaseUrl")?.EndPoint;

                    if (string.IsNullOrWhiteSpace(url))
                    {
                        throw new InvalidOperationException("BaseUrl endpoint not configured.");
                    }

                    var token = await Login(url);
                    if (string.IsNullOrEmpty(token))
                    {
                        throw new InvalidOperationException("Authentication failed, no token returned");
                    }
                        
                    var getUrl = $"{url}/api/Account/get-virtual-account";

                    var headers = new Dictionary<string, string>();
                    headers["Authorization"] = $"{Constants.Bearer} {token}";

                    var payload = new
                    {
                        AccountId = request.TerminalId,
                        MerchantId = request.MerchantId,
                    };

                    var response = await httpClientService.SendAsync<object, GetAccountResponseDto>(HttpMethod.Post, getUrl, payload, headers);
                    if (response == null || !response.IsSuccess)
                    {
                        if(virtualAccount.ShouldCreate)
                        {
                            var createResponse = await CreateVirtualAccount(url, bank,
                                request.TerminalId, request.MerchantId, virtualAccount.AccountName, virtualAccount.AccountType, virtualAccount, headers);
                            if (createResponse == null)
                                return ApiResponse<MerchantAccountResponseModel>.Failure($"Failed to create virtual account", StatusCodes.Status400BadRequest);

                            return ApiResponse<MerchantAccountResponseModel>.Success(createResponse, "Virtual account created successfully.");
                        }
                        return ApiResponse<MerchantAccountResponseModel>.Failure($"Failed to retrieve virtual account", StatusCodes.Status400BadRequest);
                    }

                    
                    virtualAccount.AccountNumber = response.data.AccountNumber;
                    //virtualAccount.AccountType = response.data.AccountType;
                    virtualAccount.ResponseMessage = response.data.Message;
                    virtualAccount.ResponseCode = response.data.ResponseCode;
                    virtualAccount.IsSuccessful = response.data.IsSuccessful;
                    virtualAccount.Status = "Active";
                    virtualAccount.IsUsed = true;
                    virtualAccount.ShouldCreate = false;
                    virtualAccount.Time = DateTime.UtcNow;

                    await context.SaveChangesAsync();
                }

                var responseModel = virtualAccount.ToMerchantAccountResponse();

                return ApiResponse<MerchantAccountResponseModel>.Success(responseModel, "Virtual account details retrieved successfully.");


            }
            catch (Exception ex)
            {
                //logger.LogError(ex, "Error retrieving virtual account details for Fadipe.");
                return ApiResponse<MerchantAccountResponseModel>.Failure("An error occurred while retrieving virtual account details. Please try again later.");
            }
        }

        public async Task<MerchantAccountResponseModel> CreateVirtualAccount(string createUrl, BankDetails bank,
            string accountId, string merchantId, string accountName, string accountType, MerchantAccountEntity virtualAccount, Dictionary<string,string> header)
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

                var response = await httpClientService.SendAsync<object, CreateAccountResponseDto>(HttpMethod.Post, url, payload, header);
                if (response == null || !response.IsSuccess)
                {
                    return null;
                }

                virtualAccount.AccountNumber = response.data.AccountNumber;
                virtualAccount.ResponseMessage = response.data.ResponseMessage;
                virtualAccount.ResponseCode = response.data.ResponseCode;
                virtualAccount.IsSuccessful = response.data.IsSuccessful;
                virtualAccount.Status = "Active";
                virtualAccount.IsUsed = true;
                virtualAccount.ShouldCreate = false;
                virtualAccount.Time = DateTime.UtcNow;
               
                await context.SaveChangesAsync();

                var responseModel = virtualAccount.ToMerchantAccountResponse();
                return responseModel;
            }


            catch (Exception ex)
            {
                return null;
            }

        }
    }
}
