using FluentValidation;
using QuizApp.Application.DTOs.Auth;

namespace QuizApp.Application.Validators
{
    public class LoginDtoValidator : AbstractValidator<LoginDto>
    {
        public LoginDtoValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty()
                .EmailAddress()
                .MaximumLength(256);

            RuleFor(x => x.Password)
            .NotEmpty();
        }
    }
}
