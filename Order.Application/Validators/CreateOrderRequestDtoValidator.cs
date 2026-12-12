using FluentValidation;
using Order.Application.DTOs;

namespace Order.Application.Validators
{
    public class CreateOrderRequestDtoValidator
        : AbstractValidator<CreateOrderRequestDto>
    {
        public CreateOrderRequestDtoValidator()
        {
            RuleFor(x => x.CustomerId)
                .GreaterThan(0)
                .WithMessage("El CustomerId debe ser mayor a 0.");

            RuleFor(x => x.Items)
                .NotNull()
                .NotEmpty()
                .WithMessage("La orden debe contener al menos un producto.");

            RuleForEach(x => x.Items)
                .SetValidator(new CreateOrderItemRequestDtoValidator());
        }
    }

    public class CreateOrderItemRequestDtoValidator
        : AbstractValidator<CreateOrderItemRequestDto>
    {
        public CreateOrderItemRequestDtoValidator()
        {
            RuleFor(x => x.ProductId)
                .GreaterThan(0)
                .WithMessage("El ProductId debe ser mayor a 0.");

            RuleFor(x => x.Quantity)
                .GreaterThan(0)
                .WithMessage("La cantidad debe ser mayor a 0.");
        }
    }
}
