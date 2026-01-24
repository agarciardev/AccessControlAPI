using MediatR;
using AccessControl.Application.DTOs;
using ErrorOr;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AccessControl.Application.Abstractions.Interfaces;

namespace AccessControl.Application.Features.Visitas.Queries.GetVisitasByHost
{
    public class GetVisitasByHostQueryHandler:IRequestHandler<GetVisitasByHostQuery, ErrorOr<IReadOnlyList<VisitaDTO>>>
    {
        private readonly IUnitOfWork _unitOfWork;
        public GetVisitasByHostQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ErrorOr<IReadOnlyList<VisitaDTO>>> Handle(GetVisitasByHostQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var visitas = await _unitOfWork.Visita.GetVisitasByHost(request.HostId);
                var visitasDTO = visitas.Select(v => new VisitaDTO
                {
                    Id = v.Id,
                    VisitanteId = v.VisitanteId,
                    EntryTime = v.EntryTime,
                    ExitTime = v.ExitTime,
                    HostId = v.HostId,
                    Status = v.Status
                }).ToList();
                return visitasDTO;
            }
            catch (Exception ex)
            {

                return Error.Unexpected(
                    "UnexpectedError",
                    $"Ha ocurrido un error inesperado al obtener las visitas para el host con ID {request.HostId}: {ex.Message}"
                    );
            }
        }
    }
}
