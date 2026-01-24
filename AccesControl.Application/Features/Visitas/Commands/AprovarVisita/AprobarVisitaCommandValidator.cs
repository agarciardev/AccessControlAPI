using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccessControl.Application.Features.Visitas.Commands.AprovarVisita
{
    public class AprobarVisitaCommandValidator:AbstractValidator<AprobarVisitaCommand>
    {
        public AprobarVisitaCommandValidator()
        {
            RuleFor(x => x.VisitaId)
                .NotEmpty().WithMessage("El ID de la visita no puede estar vacío.")
                .NotEqual(Guid.Empty).WithMessage("El ID de la visita no puede ser un GUID vacío.");
            RuleFor(x => x.ApprovedBy)
                .NotEmpty().WithMessage("El ID del aprobador no puede estar vacío.")
                .NotEqual(Guid.Empty).WithMessage("El ID del aprobador no puede ser un GUID vacío.");
        }
    }
}
