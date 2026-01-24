using AccessControl.Application.Abstractions.Interfaces;
using AccessControl.Application.DTOs;
using ErrorOr;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccessControl.Application.Features.Visitas.Queries.GetVisitaById
{
    public class GetVisitaByIdQueryHandler:IRequestHandler<GetVisitaByIdQuery, ErrorOr<VisitaDTO>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetVisitaByIdQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ErrorOr<VisitaDTO>> Handle(GetVisitaByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var visita = await _unitOfWork.Visita.GetByIdAsync(request.VisitaId);
                if (visita == null)
                {
                    return Error.NotFound(description: $"La visita con ID {request.VisitaId} no fue encontrada.");
                }
                var visitaDTO = new VisitaDTO
                {
                    Id = visita.Id,
                    HostId = visita.HostId,
                    VisitanteId = visita.VisitanteId,
                    ApprobedById = visita.ApprovedById,
                    EntryTime = visita.EntryTime,
                    ExitTime = visita.ExitTime,
                    Status = visita.Status,
                    Description = visita.Description
                };
                return visitaDTO;
            }
            catch (Exception ex)
            {
                return Error.Unexpected(
                    "UnexpectedError",
                    $"Ocurrió un error inesperado al intentar obtener la visita:  {ex.Message}"
                    );
            }
        }
    }
}
