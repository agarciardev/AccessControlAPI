using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccessControl.Application.Features.Visitas.Commands.ReprogramarVisita
{
    public class ReprogramarVisitaCommandValidator:AbstractValidator<ReprogramarVisitaCommand>
    {
        public ReprogramarVisitaCommandValidator()
        {
            RuleFor(x => x.VisitaId)
                .NotEmpty()
                .NotEqual(Guid.Empty)
                .WithMessage("El ID de la visita es requerido");

            RuleFor(x => x.EntryTime)
                .NotEmpty()
                .GreaterThanOrEqualTo(DateTime.UtcNow)
                .WithMessage("La fecha y la hora no pueden ser menores a la fecha y hora actuales");
        }
    }
}
