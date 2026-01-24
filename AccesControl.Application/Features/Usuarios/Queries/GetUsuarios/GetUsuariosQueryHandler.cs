using AccessControl.Application.Abstractions.Interfaces;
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
    public class GetUsuariosQueryHandler : IRequestHandler<GetUsuariosQuery, ErrorOr<IReadOnlyList<UsuarioDTO>>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetUsuariosQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<ErrorOr<IReadOnlyList<UsuarioDTO>>> Handle(GetUsuariosQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var usuarios = await _unitOfWork.Usuario.GetUsuarios();
                var usuarioDTOs = usuarios.Select(u => new UsuarioDTO
                {
                    Id = u.Id,
                    Email = u.Email,
                    Role = u.Role
                }).ToList();

                return usuarioDTOs;
            }
            catch (Exception ex)
            {
                return Error.Unexpected(
                    "UnexpectedError",
                     $"Error inesperado al obtener la lista de usuarios: {ex.Message}"
                    );
            }
        }
    }
}
