using FluentValidation;
using ReservationManagerApi.Dtos.Requests;

namespace ReservationManagerApi.Validators;

/// <summary>ユーザー登録の入力検証</summary>
public class RegisterRequestValidator : AbstractValidator<RegisterRequest>
{
    public RegisterRequestValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("メールアドレスは必須です。")
            .EmailAddress().WithMessage("有効なメールアドレスを入力してください。")
            .MaximumLength(256);

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("パスワードは必須です。")
            .MinimumLength(8).WithMessage("パスワードは8文字以上で入力してください。");
    }
}
