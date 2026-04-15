using FluentValidation;
using Logistika.Models.Entities;

namespace Logistika.Validators;

public class OrderValidator : AbstractValidator<Order>
{
    public OrderValidator()
    {
        RuleFor(o => o.ClientId)
            .GreaterThan(0).WithMessage("Клиент обязателен");

        RuleFor(o => o.DestinationAddress)
            .NotEmpty().WithMessage("Адрес доставки обязателен");

        RuleFor(o => o.CargoWeightTon)
            .GreaterThan(0).WithMessage("Вес груза должен быть больше 0")
            .LessThanOrEqualTo(100).WithMessage("Вес груза не может превышать 100 тонн");

        RuleFor(o => o.DistanceKm)
            .GreaterThan(0).WithMessage("Расстояние должно быть больше 0");

        RuleFor(o => o.PlannedDeliveryDate)
            .NotNull().WithMessage("Плановая дата доставки обязательна");
    }
}
