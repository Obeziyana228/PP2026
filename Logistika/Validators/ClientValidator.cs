using FluentValidation;
using Logistika.Models.Entities;

namespace Logistika.Validators;

public class ClientValidator : AbstractValidator<Client>
{
    public ClientValidator()
    {
        RuleFor(c => c.Name)
            .NotEmpty().WithMessage("Название клиента обязательно")
            .MaximumLength(200).WithMessage("Название не более 200 символов");

        RuleFor(c => c.Phone)
            .NotEmpty().WithMessage("Телефон обязателен")
            .Matches(@"^\+?[\d\s\-\(\)]{7,20}$").WithMessage("Некорректный формат телефона");

        RuleFor(c => c.Email)
            .EmailAddress().WithMessage("Некорректный email")
            .When(c => !string.IsNullOrEmpty(c.Email));

        RuleFor(c => c.Inn)
            .Matches(@"^\d{10}$|^\d{12}$").WithMessage("ИНН должен содержать 10 или 12 цифр")
            .When(c => !string.IsNullOrEmpty(c.Inn));
    }
}
