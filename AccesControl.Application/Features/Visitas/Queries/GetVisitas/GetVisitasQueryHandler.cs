using MediatR;
using ErrorOr;
using AccessControl.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AccessControl.Application.Abstractions.Interfaces;

namespace AccessControl.Application.Features.Visitas.Queries.GetVisitas
{
    public class GetVisitasQueryHandler: IRequestHandler<GetVisitasQuery, ErrorOr<IReadOnlyList<VisitaDTO>>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetVisitasQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ErrorOr<IReadOnlyList<VisitaDTO>>> Handle(GetVisitasQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var visitas = await _unitOfWork.Visita.GetVisitasAsync();

                if (visitas == null || !visitas.Any())
                {
                    return Error.NotFound
                        (
                         "VisitasNotFound",
                         "No se encontraron visitas registradas."
                        );
                }

                var visitaDTOs = visitas.Select(v => new VisitaDTO
                {
                    Id = v.Id,
                    VisitanteId = v.VisitanteId,
                    EntryTime = v.EntryTime,
                    ExitTime = v.ExitTime,
                    HostId = v.HostId
                }).ToList();

                return visitaDTOs;
            }
            catch (Exception ex)
            {
                return Error.Unexpected
                    (
                     "UnexpectedError",
                     $"Ha ocurrido un error inesperado al obtener las visitas: {ex.Message}"
                    );
            }
        }
    }
}
