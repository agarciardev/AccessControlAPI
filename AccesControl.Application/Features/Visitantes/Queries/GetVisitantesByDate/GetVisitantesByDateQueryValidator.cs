

using FluentValidation;

namespace AccessControl.Application.Features.Visitantes.Queries.GetVisitantesByDate
{
    public class GetVisitantesByDateQueryValidator: AbstractValidator<GetVisitantesByDateQuery>
    {
        public GetVisitantesByDateQueryValidator()
        {
            RuleFor(x => x.FechaInicio)
                .NotEmpty()
                .WithMessage("La fecha de incio es obligatoria")
                .Must(date => date <= DateTime.Today)
                .WithMessage("La fecha de inicio no puede ser mayor al día de hoy");

            RuleFor(x => x.FechaFin)
                .NotEmpty()
                .WithMessage("La fecha de fin es obligatoria")
                .Must(date => date >= DateTime.Today)
                .WithMessage("La fecha de fin no puede ser menor al día de hoy")
                .GreaterThanOrEqualTo(x => x.FechaInicio)
                .WithMessage("La fecha de fin no puede ser menor a la fecha de inicio");
        }
    }
}
