using FluentValidation;
using FluentValidation.Validators;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccessControl.Application.Features.Usuarios.Commands.CambiarRolUsuario
{
    public class CambiarRolUsuarioCommandValidator:AbstractValidator<CambiarRolUsuarioCommand>
    {
        public CambiarRolUsuarioCommandValidator() {
            RuleFor(x => x.Id)
                .NotEmpty()
                .WithMessage("El ID es requerido");

            RuleFor(x => x.Role)
                .NotEmpty()
                .IsInEnum()
                .WithMessage("Debe ser un Rol válido");
        
        }
    }
}
