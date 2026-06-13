using Microsoft.AspNetCore.Mvc;

namespace Virtual_Account_Management_API.VirtualAccount.API.Controllers
{
    public abstract class BaseController : ControllerBase
    {
        protected BaseController()
        {
            
        }

        //public IActionResult SuccessResponse(object? data, string? message = null)
        //{
        //    return Ok(new
        //    {
        //        StatusCode = 200,
        //        message ?? "Request was successful.",
        //        data ?? null,
        //    });
        //}


    }
}
