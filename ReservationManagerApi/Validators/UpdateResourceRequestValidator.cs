using FluentValidation;
using ReservationManagerApi.Dtos.Requests;

namespace ReservationManagerApi.Validators;

/// <summary>リソース更新の入力検証</summary>
public class UpdateResourceRequestValidator : AbstractValidator<UpdateResourceRequest>
{
    public UpdateResourceRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("リソース名は必須です。")
            .MaximumLength(200);

        RuleFor(x => x.Description)
            .MaximumLength(1000)
            .When(x => x.Description != null);
    }
}
