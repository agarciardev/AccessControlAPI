using AccessControl.Application.DTOs;
using ErrorOr;
using MediatR;


namespace AccessControl.Application.Features.Visitantes.Queries.BuscarVisitante
{
    public record BuscarVisitanteQuery(string parametro):IRequest<ErrorOr<VisitanteDTO>>;
 
}
