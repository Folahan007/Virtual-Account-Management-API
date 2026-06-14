using Microsoft.AspNetCore.Mvc;
using Virtual_Account_Management_API.VirtualAccount.Domain.Models.ResponseModels;

namespace Virtual_Account_Management_API.VirtualAccount.API.Controllers
{
    public abstract class BaseController : ControllerBase
    {
        protected BaseController()
        {
        }

        protected IActionResult Success<T>(T data, string message = "Success")
        {
            return Ok(new ApiResponse<T>
            {
                Success = true,
                Message = message,
                Data = data
            });
        }

        protected IActionResult Success(string message = "Success")
        {
            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = message,
                Data = null
            });
        }
        protected IActionResult Fail(string message)
        {
            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Message = message,
                Data = null
            });
        }
    }
}
