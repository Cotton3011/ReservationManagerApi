using FluentValidation;
using ReservationManagerApi.Dtos.Requests;

namespace ReservationManagerApi.Validators;

/// <summary>予約作成の入力検証（詳細な業務ルールは Service 層で実施）</summary>
public class CreateReservationRequestValidator : AbstractValidator<CreateReservationRequest>
{
    public CreateReservationRequestValidator()
    {
        RuleFor(x => x.ResourceId)
            .NotEmpty().WithMessage("リソースIDは必須です。");

        RuleFor(x => x.StartTime)
            .NotEmpty().WithMessage("開始時刻は必須です。");

        RuleFor(x => x.EndTime)
            .NotEmpty().WithMessage("終了時刻は必須です。")
            .GreaterThan(x => x.StartTime)
            .WithMessage("終了時刻は開始時刻より後である必要があります。");
    }
}
