using AccessControl.Application.Abstractions.Interfaces;
using AccessControl.Application.DTOs;
using ErrorOr;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccessControl.Application.Features.Visitantes.Queries.GetVisitantesByDate
{
    public class GetVisitantesByDateQueryHandler:IRequestHandler<GetVisitantesByDateQuery, ErrorOr<IReadOnlyList<VisitanteDTO>>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetVisitantesByDateQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }   

        public async Task<ErrorOr<IReadOnlyList<VisitanteDTO>>> Handle(GetVisitantesByDateQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var visitantes = await _unitOfWork.Visitante.GetVisitantesByDateAsync(request.FechaInicio, request.FechaFin);
                
                if (visitantes == null || !visitantes.Any())
                {
                    return Error.NotFound(
                        "VisitantesNotFound",
                        "No se encontraron visitantes en el rango de fechas especificado."
                        );
                }

                var visitantesDTO = visitantes.Select(visitante => new VisitanteDTO
                {
                    Id = visitante.Id,
                    Name = visitante.Name,
                    LastName = visitante.LastName,
                    IdentityDocumet = visitante.IdentityDocumet,
                    Telephone = visitante.Telephone,
                    Email = visitante.Email
                }).ToList();

                return visitantesDTO;
            }
            catch (Exception ex)
            {
                return Error.Unexpected(
                    "UnexpectedError",
                    $"Ocurrió un error inesperado al obtener los visitantes: {ex.Message}"
                    );
            }
        }
    }
}
