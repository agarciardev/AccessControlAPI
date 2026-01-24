using AccessControl.Application.Abstractions.Interfaces;
using AccessControl.Application.DTOs;
using ErrorOr;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccessControl.Application.Features.Usuarios.Queries.GetUsuarioById
{
    public class GetUsuarioByIdQueryHandler: IRequestHandler<GetUsuarioByIdQuery, ErrorOr<UsuarioDTO>>
    {
        readonly private IUnitOfWork _unitOfWork;

        public GetUsuarioByIdQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ErrorOr<UsuarioDTO>> Handle(GetUsuarioByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var list = await _unitOfWork.Usuario.GetUsuarioById(request.Id);

                if (list == null)
                {
                    return Error.Failure
                   (
                   "Error",
                   $"Error al intentar obtener información del usuario"
                   );
                }

                return list;
            }
            catch (Exception ex)
            {
                return Error.Unexpected
                    (
                    "UnexpectedError",
                    $"Error inpesperado: {ex.Message}"
                    );
            }
        }
    }
}
