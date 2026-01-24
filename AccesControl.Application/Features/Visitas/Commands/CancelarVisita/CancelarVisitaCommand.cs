using ErrorOr;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccessControl.Application.Features.Visitas.Commands.CancelarVisita
{
    public record CancelarVisitaCommand(Guid VisitaId) : IRequest<ErrorOr<bool>>;
}
