using Microsoft.AspNetCore.Mvc;
using Virtual_Account_Management_API.VirtualAccount.Application.Models.ResponseModels;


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
                IsSuccess = true,
                Message = message,
                Data = data
            });
        }

        protected IActionResult Response<T>(T data, string message = null)
        {
            return Ok(new ControllerResponseModel<T>
            {
                Message = message,
                Data = data
            });
        }
        protected IActionResult Fail(string message)
        {
            return BadRequest(new ApiResponse<object>
            {
                IsSuccess = false,
                Message = message,
                Data = null
            });
        }
    }
}
