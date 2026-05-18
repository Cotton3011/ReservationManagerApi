using FluentValidation;
using ReservationManagerApi.Dtos.Requests;

namespace ReservationManagerApi.Validators;

/// <summary>ログインの入力検証</summary>
public class LoginRequestValidator : AbstractValidator<LoginRequest>
{
    public LoginRequestValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Password).NotEmpty();
    }
}
