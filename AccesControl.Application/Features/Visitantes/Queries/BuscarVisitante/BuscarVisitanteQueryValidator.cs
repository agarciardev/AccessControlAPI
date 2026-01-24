using FluentValidation;


namespace AccessControl.Application.Features.Visitantes.Queries.BuscarVisitante
{
    public class BuscarVisitanteQueryValidator:AbstractValidator<BuscarVisitanteQuery>
    {
        public BuscarVisitanteQueryValidator()
        {
            RuleFor(x => x.parametro)
                .NotEmpty()
                .WithMessage("El parámetro de búsqueda no puede estar vacío.");
        }
    }
}
