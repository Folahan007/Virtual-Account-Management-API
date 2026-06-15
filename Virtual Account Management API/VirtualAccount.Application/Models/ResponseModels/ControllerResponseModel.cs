namespace Virtual_Account_Management_API.VirtualAccount.Application.Models.ResponseModels
{
    public class ControllerResponseModel<T>
    {
        public string Message { get; set; }
        public T Data { get; set; }
    }
}
