using ErrorOr;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccessControl.Application.Features.Visitas.Commands.CrearVisita
{
    public record CrearVisitaCommand(
        Guid VisitanteId,
        Guid HostId,
        Guid CreatedBy,
        DateTime EntryTime,
        string Descripcion
    ):IRequest<ErrorOr<bool>>;
}
