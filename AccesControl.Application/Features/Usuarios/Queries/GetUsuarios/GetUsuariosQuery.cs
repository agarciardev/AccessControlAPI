using AccessControl.Application.DTOs;
using ErrorOr;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccessControl.Application.Features.Usuarios.Queries.GetUsuarios
{
    public record GetUsuariosQuery():IRequest<ErrorOr<IReadOnlyList<UsuarioDTO>>>;
}
