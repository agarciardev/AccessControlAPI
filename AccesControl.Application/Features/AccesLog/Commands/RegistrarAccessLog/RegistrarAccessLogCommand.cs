
using ErrorOr;
using MediatR;

namespace AccessControl.Application.Features.AccesLog.Commands.RegistrarAccessLog
{
    public record RegistrarAccessLogCommand(
        Guid VisitaId,
        string Action,
        Guid PerformedBy
    ) : IRequest<ErrorOr<bool>>;
}