using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccessControl.Application.Features.Visitas.Queries.GetVisitasByDate
{
    public class GetVisitasByDateQueryValidator:AbstractValidator<GetVisitasByDateQuery>
    {
        public GetVisitasByDateQueryValidator()
        {
            RuleFor(x => x.fechaInicio)
                .LessThanOrEqualTo(x => x.fechaFin)
                .WithMessage("La fecha de inicio debe ser anterior o igual a la fecha de fin.");

            RuleFor(x => x.fechaFin)
                .GreaterThanOrEqualTo(x => x.fechaInicio)
                .WithMessage("La fecha de fin debe ser posterior o igual a la fecha de inicio.");
        }
    }
}
