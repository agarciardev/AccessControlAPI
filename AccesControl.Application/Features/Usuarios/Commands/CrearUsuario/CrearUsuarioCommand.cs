using MediatR;
using ErrorOr;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AccessControl.Application.DTOs;
using AccessControl.Domain.Entities;
using AccessControl.Domain.Enums;

namespace AccessControl.Application.Features.Usuarios.Commands.CrearUsuario
{
    public record CrearUsuarioCommand(
        string Email,
        string Password,
        UserRole Role        
        ):IRequest<ErrorOr<Guid>>;
}
