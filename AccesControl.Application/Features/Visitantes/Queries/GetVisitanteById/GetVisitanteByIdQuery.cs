using AccessControl.Application.DTOs;
using ErrorOr;
using MediatR;

namespace AccessControl.Application.Features.Visitantes.Queries.GetVisitanteById
{
  public record GetVisitanteByIdQuery(
      Guid Id
      ):IRequest<ErrorOr<VisitanteDTO>>;

}
