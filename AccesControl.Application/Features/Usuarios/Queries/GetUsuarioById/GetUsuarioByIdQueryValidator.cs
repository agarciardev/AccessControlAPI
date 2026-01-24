using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccessControl.Application.Features.Usuarios.Queries.GetUsuarioById
{
    public class GetUsuarioByIdQueryValidator:AbstractValidator<GetUsuarioByIdQuery>
    {
        public GetUsuarioByIdQueryValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty()
                .WithMessage("El ID es requerido");
        }
    }
}
