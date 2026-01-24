using MediatR;
using ErrorOr;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccessControl.Application.Features.Visitas.Commands.AprovarVisita
{
    public record AprobarVisitaCommand(
        Guid VisitaId,
        Guid ApprovedBy
        ):IRequest<ErrorOr<bool>>;
}
