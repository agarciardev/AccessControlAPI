using AccessControl.Application.Abstractions.Interfaces;
using AccessControl.Domain.Entities;
using ErrorOr;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccessControl.Application.Features.Usuarios.Commands.CambiarRolUsuario
{
    public class CambiarRolUsuarioCommandHandler : IRequestHandler<CambiarRolUsuarioCommand, ErrorOr<bool>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CambiarRolUsuarioCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ErrorOr<bool>> Handle(CambiarRolUsuarioCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var cambio = await _unitOfWork.Usuario.CambiarRolUsuario(request.Id, request.Role);

                if (!cambio)
                {
                    return Error.Failure(
                        "Error",
                        "Error al intentar cambiar el rol del usuario"
                        );
                }

               return cambio;
            }
            catch (Exception ex)
            {

                return Error.Unexpected(
                    "UnexpectedError", 
                    $"Error inesperado al actualizar el rol del usuario: {ex.Message}"
                    );
            }
        }
    }
}
