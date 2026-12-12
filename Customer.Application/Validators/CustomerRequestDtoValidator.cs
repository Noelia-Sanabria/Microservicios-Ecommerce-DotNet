using FluentValidation;
using Customer.Application.DTOs;

namespace Customer.Application.Validators
{
    public class CustomerRequestDtoValidator : AbstractValidator<CustomerRequestDto>
    {
        public CustomerRequestDtoValidator()
        {
            RuleFor(x => x.Nombre)
                .NotEmpty()
                .WithMessage("El nombre es obligatorio.");

            RuleFor(x => x.Email)
                .NotEmpty()
                .WithMessage("El email es obligatorio.")
                .EmailAddress()
                .WithMessage("El email no tiene un formato válido.");

            RuleFor(x => x.Direccion)
                .NotNull()
                .WithMessage("La dirección es obligatoria.");
        }
    }
}