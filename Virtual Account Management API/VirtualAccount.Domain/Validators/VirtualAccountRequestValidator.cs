using FluentValidation;
using Virtual_Account_Management_API.VirtualAccount.Domain.Models.RequestModels;

namespace Virtual_Account_Management_API.VirtualAccount.Domain.Validators
{
    public class VirtualAccountRequestValidator : AbstractValidator<VirtualAccountRequestModel>
    {
        public VirtualAccountRequestValidator()
        {
            RuleFor(x=> x.BankCode).NotEmpty().WithMessage("Bank code is required.");
        }
    }
}
