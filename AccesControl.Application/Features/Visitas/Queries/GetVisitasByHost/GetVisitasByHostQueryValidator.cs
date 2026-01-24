using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccessControl.Application.Features.Visitas.Queries.GetVisitasByHost
{
    public class GetVisitasByHostQueryValidator:AbstractValidator<GetVisitasByHostQuery>
    {
        public GetVisitasByHostQueryValidator()
        {
            RuleFor(x => x.HostId)
                .NotEmpty().WithMessage("El ID del host no puede estar vacío.")
                .NotEqual(Guid.Empty).WithMessage("El ID del host no puede ser un GUID vacío.");
        }
    }
}
