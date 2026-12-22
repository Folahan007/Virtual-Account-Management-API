using Azure.Core;
using Microsoft.AspNetCore.Mvc;
using Virtual_Account_Management_API.VirtualAccount.Application.Models.RequestModels;
using Virtual_Account_Management_API.VirtualAccount.Application.Services.Business_Logic.Interfaces;
using Virtual_Account_Management_API.VirtualAccount.Domain.Entities;

namespace Virtual_Account_Management_API.VirtualAccount.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AccountController : BaseController
    {
        private IAccountService accountService;

        public AccountController(IAccountService accountService)
        {
            this.accountService = accountService;
        }

        [HttpPost("merchant-account")]
        public async Task<IActionResult> GetAccount(MerchantAccountRequestModel request)
        {
            var result = await accountService.GetMerchantAccountDetails(request);
            return Response(result);
        }

        [HttpPost("accounts")]
        public async Task<IActionResult> GetAccounts(MerchantAccountsRequestModel request)
        {
            var result = await accountService.GetAccounts(request);
            return Ok(result);
        }

        [HttpPost("transaction")]
        public async Task<IActionResult> GetTransaction()
        {
            var result = await accountService.GetTransaction();
            return Ok(result);
        }

        [HttpPost("transactions")]
        public async Task<IActionResult> GetTransactions()
        {
            var result = await accountService.GetTransactions();
            return Ok(result);
        }


    }
}
