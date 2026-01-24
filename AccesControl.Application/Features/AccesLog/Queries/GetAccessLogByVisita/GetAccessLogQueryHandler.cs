using AccessControl.Application.Abstractions.Interfaces;
using AccessControl.Application.DTOs;
using ErrorOr;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccessControl.Application.Features.AccesLog.Queries.GetAccessLogByVisita
{
    public class GetAccessLogQueryHandler:IRequestHandler<GetAccessLogQuery, ErrorOr<IReadOnlyList<AccessLogDTO>>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetAccessLogQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ErrorOr<IReadOnlyList<AccessLogDTO>>> Handle(GetAccessLogQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var accessLog = await _unitOfWork.AccessLog.GetAccessLogPorVisita(request.VisitaId);

                if (accessLog == null || !accessLog.Any())
                {
                    return Error.NotFound(description: "Registro de acceso no encontrado para la visita especificada.");
                }

                var accessLogDTOs = accessLog.Select(log => new AccessLogDTO
                {
                    Id = log.Id,
                    VisitaId = log.VisitaId,
                    Action = log.Action,
                    PerformedBy = log.PerformedBy,
                    OccurredAt = log.OccurredAt
                }).ToList();

                return accessLogDTOs;
            }
            catch (Exception ex)
            {
                return Error.Unexpected(description: $"Error al obtener el registro de acceso: {ex.Message}");
            }
        }
    }
}
