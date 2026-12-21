using FluentValidation;
using Virtual_Account_Management_API.VirtualAccount.Application.Models.RequestModels;

namespace Virtual_Account_Management_API.VirtualAccount.Application.Validators
{
    public class VirtualAccountRequestValidator : AbstractValidator<MerchantAccountRequestModel>
    {
        public VirtualAccountRequestValidator()
        {
            RuleFor(x=> x.BankCode).NotEmpty().WithMessage("Bank code is required.");
        }
    }
}
