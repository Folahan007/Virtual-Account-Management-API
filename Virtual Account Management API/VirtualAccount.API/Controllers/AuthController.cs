using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Virtual_Account_Management_API.VirtualAccount.Application.Services.Business_Logic.Interfaces;
using Virtual_Account_Management_API.VirtualAccount.Domain.Models.RequestModels;

namespace Virtual_Account_Management_API.VirtualAccount.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : BaseController
    {
        private IAuthService authService;

        public AuthController(IAuthService authService)
        {
            this.authService = authService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] UserRequestModel request)
        {
            var result = await authService.Register(request);
            return Success(result, "User registered successfully");
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] UserRequestModel request)
        {
           var result = await authService.Login(request);
            return Success(result, "Login successful");
        }



    }
}
