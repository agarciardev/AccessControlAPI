using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using ErrorOr;
using AccessControl.Application.Abstractions.Interfaces;
using AccessControl.Domain.Entities;

namespace AccessControl.Application.Features.Usuarios.Commands.CrearUsuario
{
    public class CrearUsuarioCommandHandler: IRequestHandler<CrearUsuarioCommand, ErrorOr<Guid>>
    {
        private readonly IUnitOfWork _unitOfWork;
        public CrearUsuarioCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ErrorOr<Guid>> Handle(CrearUsuarioCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var usuario = new Usuario
                {
                    Email = request.Email,
                    Role = request.Role,
                    PasswordHash = _unitOfWork.Usuario.GetPasswordHash(request.Password)
                };

                var id = await _unitOfWork.Usuario.CrearUsuarioAsync(usuario);

                await _unitOfWork.SaveChangesAsync(cancellationToken);

                if (id == null)
                {
                    return Error.Failure(
                        "Error",
                        $"No fue posible crear el usuario {request.Email}."
                        );
                }

                return id;
            }
            catch (Exception ex)
            {

                return Error.Unexpected(
                    "UnexpectedError", 
                    $"Error inesperado al intentar crear un usuario: {ex.Message}"
                    );
            }
        }
    }
}
