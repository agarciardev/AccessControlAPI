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
    public record GetVisitantesByDateQuery(
        DateTime FechaInicio,
        DateTime FechaFin
        ):IRequest<ErrorOr<IReadOnlyList<VisitanteDTO>>>;
}
