using FluentValidation;
using Logistika.Models.Entities;

namespace Logistika.Validators;

public class VehicleValidator : AbstractValidator<Vehicle>
{
    public VehicleValidator()
    {
        RuleFor(v => v.LicensePlate)
            .NotEmpty().WithMessage("Гос. номер обязателен")
            .MaximumLength(20);

        RuleFor(v => v.Model)
            .NotEmpty().WithMessage("Модель ТС обязательна");

        RuleFor(v => v.LoadCapacityTon)
            .GreaterThan(0).WithMessage("Грузоподъёмность должна быть больше 0");

        RuleFor(v => v.TariffPerKm)
            .GreaterThan(0).WithMessage("Тариф за км должен быть больше 0");

        RuleFor(v => v.FuelConsumptionPer100Km)
            .GreaterThan(0).WithMessage("Расход топлива должен быть больше 0");
    }
}
