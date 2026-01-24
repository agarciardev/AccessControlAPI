using AccessControl.Application.Abstractions.Interfaces;
using AccessControl.Domain.Entities;
using ErrorOr;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccessControl.Application.Features.Visitantes.Commands.ActualizarVisitante
{
    public class ActualizarVisianteCommandHandler: IRequestHandler<ActualizarVisianteCommand, ErrorOr<bool>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public ActualizarVisianteCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ErrorOr<bool>> Handle(ActualizarVisianteCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var visitante = new Visitante
                    (
                       request.Name,
                       request.LastName,
                       request.IdentityDocument,
                       request.Telephone,
                       request.Email
                    );

                var response = await _unitOfWork.Visitante.ActualizarVisitanteAsync(request.Id, visitante );

                if (!response)
                {
                    return Error.Failure(
                        "Error",
                        "Error al intentar actualizar el visitante"
                        );
                }

                return response;

            }
            catch (Exception ex)
            {
                return Error.Unexpected(
                    "UnexcpectedError",
                    $"Error inesperado: {ex.Message}"
                    );
            }
        }
    }
}
