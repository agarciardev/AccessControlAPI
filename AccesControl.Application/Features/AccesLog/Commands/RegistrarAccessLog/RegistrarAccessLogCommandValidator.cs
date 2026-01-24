using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccessControl.Application.Features.AccesLog.Commands.RegistrarAccessLog
{
    public class RegistrarAccessLogCommandValidator:AbstractValidator<RegistrarAccessLogCommand>
    {
        public RegistrarAccessLogCommandValidator()
        {
            RuleFor(x => x.VisitaId)
                .NotEmpty()
                .WithMessage("El Id de la visita es requerido.")
                .Must(id => id != Guid.Empty)
                .WithMessage("El Id de la visita no puede ser un GUID vacío.");
            RuleFor(x => x.Action)
                .NotEmpty()
                .WithMessage("La acción es requerida.");
            RuleFor(x => x.PerformedBy)
                .NotEmpty()
                .WithMessage("El Id del usuario que realiza la acción es requerido.")
                .Must(id => id != Guid.Empty)
                .WithMessage("El Id del usuario que realiza la acción no puede ser un GUID vacío.");
        }
    }
}
