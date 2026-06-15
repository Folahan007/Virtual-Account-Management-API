using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Virtual_Account_Management_API.VirtualAccount.Application.Models.RequestModels;
using Virtual_Account_Management_API.VirtualAccount.Application.Services.Business_Logic.Interfaces;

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
            return Response(result.Data, result.Message);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] UserRequestModel request)
        {
           var result = await authService.Login(request);
            return Response(result.Data, result.Message);
        }

        [HttpPost("refresh")]
        public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequestModel request)
        {
            var result = await authService.RefreshToken(request);
            return Response(result.Data, result.Message);
        }



    }
}
