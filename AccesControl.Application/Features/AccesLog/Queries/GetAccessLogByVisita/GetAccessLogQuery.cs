using AccessControl.Application.DTOs;
using ErrorOr;
using MediatR;


namespace AccessControl.Application.Features.AccesLog.Queries.GetAccessLogByVisita
{
    public record GetAccessLogQuery(Guid VisitaId) : IRequest<ErrorOr<IReadOnlyList<AccessLogDTO>>>;
}
