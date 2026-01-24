using MediatR;
using ErrorOr;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AccessControl.Application.Abstractions.Interfaces;
using AccessControl.Domain.Enums;

namespace AccessControl.Application.Features.Visitas.Commands.CrearVisita
{
    public class CrearVisitaCommandHandler: IRequestHandler<CrearVisitaCommand, ErrorOr<bool>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CrearVisitaCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ErrorOr<bool>> Handle(CrearVisitaCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var visita = new Domain.Entities.Visita(
                hostId: request.HostId, 
                approvedById: null,
                approvedAt: null,
                createdById: request.CreatedBy,
                visitanteId: request.VisitanteId,
                entryTime: request.EntryTime,
                exitTime: null,
                status: EstatusVisita.Pendiente,
                description: request.Descripcion
            );
               var result = await _unitOfWork.Visita.CrearVisitaAsync(visita);
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                if (!result)
                {
                    return Error.Failure(
                        "FailureCrearVisita",
                        "No fue posible crear una nueva visita"
                        );
                }

                return true;
            }
            catch (Exception ex)
            {
                return Error.Unexpected
                    (
                    "UnexpectedError",
                    $"Error inesperado: {ex.Message}"
                    );
            }
        }
    }
}
