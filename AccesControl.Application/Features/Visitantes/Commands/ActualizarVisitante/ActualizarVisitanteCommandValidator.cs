using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccessControl.Application.Features.Visitantes.Commands.ActualizarVisitante
{
    public class ActualizarVisitanteCommandValidator:AbstractValidator<ActualizarVisianteCommand>
    {
        public ActualizarVisitanteCommandValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty()
                .WithMessage("El Id es requerido");

            RuleFor(x => x.Name)
             .NotEmpty()
             .WithMessage("El nombre es requerido.");

            RuleFor(x => x.LastName)
                .NotEmpty()
                .WithMessage("El apellido es requerido");

            RuleFor(x => x.Email)
                .NotEmpty()
                .EmailAddress()
                .WithMessage("El corre electronico no puede estar vacío o el formato es incorrecto");
        }
    }
}
