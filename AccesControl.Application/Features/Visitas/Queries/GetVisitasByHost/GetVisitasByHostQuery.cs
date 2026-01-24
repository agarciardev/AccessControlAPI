using AccessControl.Application.DTOs;
using ErrorOr;
using MediatR;

namespace AccessControl.Application.Features.Visitas.Queries.GetVisitasByHost
{
    public record GetVisitasByHostQuery(Guid HostId):IRequest<ErrorOr<IReadOnlyList<VisitaDTO>>>;
}
