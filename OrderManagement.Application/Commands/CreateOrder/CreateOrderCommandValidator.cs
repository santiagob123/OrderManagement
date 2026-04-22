using FluentValidation;

namespace OrderManagement.Application.Commands.CreateOrder;

public class CreateOrderCommandValidator : AbstractValidator<CreateOrderCommand>
{
    public CreateOrderCommandValidator()
    {
        RuleFor(v => v.CustomerId)
            .NotEmpty().WithMessage("El ID del cliente es requerido.");

        RuleFor(v => v.Items)
            .NotEmpty().WithMessage("La orden debe tener al menos un item.");

        RuleForEach(v => v.Items).SetValidator(new OrderItemCommandValidator());
    }
}

public class OrderItemCommandValidator : AbstractValidator<OrderItemCommand>
{
    public OrderItemCommandValidator()
    {
        RuleFor(v => v.ProductId)
            .GreaterThan(0).WithMessage("El ID del producto es requerido.");

        RuleFor(v => v.Quantity)
            .GreaterThan(0).WithMessage("La cantidad debe ser mayor a 0.");
    }
}
