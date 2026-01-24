using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccessControl.Application.Features.Usuarios.Commands.CrearUsuario
{
    public class CrearUsuarioCommandValidator:AbstractValidator<CrearUsuarioCommand>
    {
        public CrearUsuarioCommandValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty()
                .EmailAddress()
                .WithMessage("Debe ingresar un email válido.");

            RuleFor(x => x.Password)
                .NotEmpty()
                .MinimumLength(8)
                .WithMessage("La contraseña debe tener al menos 8 caracteres.");

            RuleFor(x => x.Role)
                .IsInEnum();
        }
    }
}
