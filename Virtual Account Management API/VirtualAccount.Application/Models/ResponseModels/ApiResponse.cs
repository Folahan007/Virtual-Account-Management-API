namespace Virtual_Account_Management_API.VirtualAccount.Application.Models.ResponseModels
{
    public class ApiResponse<T>
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; } = string.Empty;
        public T? Data { get; set; }
        public int StatusCode { get; set; }

        public static ApiResponse<T> Success(T data, string message = null, int statusCode = StatusCodes.Status200OK)
        {
            return new ApiResponse<T>
            {
                IsSuccess = true,
                Message = message ?? "Successful",
                Data = data,
                StatusCode = statusCode
            };
        }

        public static ApiResponse<T> Failure(string message = null, int statusCode = StatusCodes.Status400BadRequest)
        {
            return new ApiResponse<T>
            {
                IsSuccess = false,
                Message = message ?? "Failed",
                StatusCode = statusCode,
            };
        }

        public static ApiResponse<T> Info(string message = null)
        {
            return new ApiResponse<T>
            {
                IsSuccess = true,
                Message = message,
            };
        }


    }

}


