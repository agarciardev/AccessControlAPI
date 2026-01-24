using AccessControl.Domain.Enums;
using ErrorOr;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccessControl.Application.Features.Usuarios.Commands.CambiarRolUsuario
{
    public record CambiarRolUsuarioCommand(
        Guid Id,
        UserRole Role
        ):IRequest<ErrorOr<bool>>;
}
