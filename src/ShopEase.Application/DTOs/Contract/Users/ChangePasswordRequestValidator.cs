using FluentValidation;
using ShopEase.Application.Abstraction.Consts;

namespace ShopEase.Application.DTOs.Contract.Users
{
    public class ChangePasswordRequestValidator : AbstractValidator<ChangePasswordRequest>
    {
        public ChangePasswordRequestValidator()
        {

            RuleFor(x => x.CurrentPassword)
                .NotEmpty();


            RuleFor(x => x.NewPassword)
                .NotEmpty()
                .Matches(RegexPatterns.Password)
                .NotEqual(x => x.CurrentPassword)
                .WithMessage("New password must be different from the current password.");


        }


    }
}
