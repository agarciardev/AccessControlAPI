using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccessControl.Application.Features.Visitas.Queries.GetVisitaById
{
    public class GetVisitaByIdQueryValidator:AbstractValidator<GetVisitaByIdQuery>
    {
        public GetVisitaByIdQueryValidator()
        {
            RuleFor(x => x.VisitaId)
                .NotEmpty()
                .WithMessage("El Id de la visita es requerido.")
                .Must(id => id != Guid.Empty)
                .WithMessage("El Id de la visita no puede ser un GUID vacío.");
        }
    }
}
