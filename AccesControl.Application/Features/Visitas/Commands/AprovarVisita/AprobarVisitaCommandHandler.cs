using MediatR;
using ErrorOr;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AccessControl.Application.Abstractions.Interfaces;
using AccessControl.Domain.Enums;

namespace AccessControl.Application.Features.Visitas.Commands.AprovarVisita
{
    public class AprobarVisitaCommandHandler:IRequestHandler<AprobarVisitaCommand, ErrorOr<bool>>
    {
        private readonly IUnitOfWork _unitOfWork;
        public AprobarVisitaCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ErrorOr<bool>> Handle(AprobarVisitaCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var visita = await _unitOfWork.Visita.GetByIdAsync(request.VisitaId);

                if (visita == null)
                {
                    return Error.NotFound(
                        "VisitaNotFound",
                        $"No se encontró una visita con el ID {request.VisitaId}"
                        );
                }

                visita.Status = EstatusVisita.Aprobada;
                visita.ApprovedById = request.ApprovedBy;
                visita.ApprovedAt = DateTime.UtcNow;

                var result = await _unitOfWork.Visita.AprobarVisitaAsync(visita);
                if (!result)
                {
                    return Error.Failure(
                        "UpdateFailed",
                        $"No se pudo actualizar el estado de la visita con ID {request.VisitaId}"
                        );
                }
                return true;
            }
            catch (Exception ex)
            {
                return Error.Unexpected(
                    "UnexpectedError",
                    $"Ha ocurrido un error inesperado al aprobar la visita con ID {request.VisitaId}: {ex.Message}"
                    );
            }
        }
    }
}
