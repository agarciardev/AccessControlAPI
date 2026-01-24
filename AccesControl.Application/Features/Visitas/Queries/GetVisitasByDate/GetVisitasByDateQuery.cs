using MediatR;
using ErrorOr;
using AccessControl.Application.DTOs;

namespace AccessControl.Application.Features.Visitas.Queries.GetVisitasByDate
{
    public record GetVisitasByDateQuery(
        DateTime fechaInicio, 
        DateTime fechaFin
        ):IRequest<ErrorOr<IReadOnlyList<VisitaDTO>>>;
}
