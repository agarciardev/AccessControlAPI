using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccessControl.Application.Features.Visitantes.Queries.GetVisitanteById
{
    public class GetVisitanteByIdQueryValidator:AbstractValidator<GetVisitanteByIdQuery>
    {
        public GetVisitanteByIdQueryValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty()
                .WithMessage("El Id del visitante no puede estar vacío.");
        }
    }
}
