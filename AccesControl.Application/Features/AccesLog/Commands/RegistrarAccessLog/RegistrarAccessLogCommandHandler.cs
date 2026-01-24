using AccessControl.Application.Abstractions.Interfaces;
using AccessControl.Domain.Entities;
using ErrorOr;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccessControl.Application.Features.AccesLog.Commands.RegistrarAccessLog
{
    public class RegistrarAccessLogCommandHandler:IRequestHandler<RegistrarAccessLogCommand, ErrorOr<bool>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public RegistrarAccessLogCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ErrorOr<bool>> Handle(RegistrarAccessLogCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var accessLog = new AccessLog
                {
                    VisitaId = request.VisitaId,
                    Action = request.Action,
                    PerformedBy = request.PerformedBy,
                    OccurredAt = DateTime.UtcNow
                };

                await _unitOfWork.AccessLog.RegistrarAccessLog(accessLog);

                await _unitOfWork.SaveChangesAsync(cancellationToken);

                return true;
            }
            catch (Exception ex)
            {
                return Error.Unexpected(description: $"Error al registrar el acceso: {ex.Message}");
            }
        }
    }
}
