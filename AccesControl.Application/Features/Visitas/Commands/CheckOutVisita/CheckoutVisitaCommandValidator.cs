using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccessControl.Application.Features.Visitas.Commands.CheckOutVisita
{
    public class CheckoutVisitaCommandValidator: AbstractValidator<CheckoutVisitaCommand>
    {
        public CheckoutVisitaCommandValidator()
        {
            RuleFor(x => x.VisitaId)
                .NotEmpty().WithMessage("El ID de la visita no puede estar vacío.")
                .NotEqual(Guid.Empty).WithMessage("El ID de la visita no puede ser un GUID vacío.");
        }
    }
}
