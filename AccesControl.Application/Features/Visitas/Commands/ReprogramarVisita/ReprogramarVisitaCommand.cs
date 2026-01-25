using ErrorOr;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccessControl.Application.Features.Visitas.Commands.ReprogramarVisita
{
   public record ReprogramarVisitaCommand
        (
            Guid VisitaId,
            DateTime EntryTime
       ):IRequest<ErrorOr<bool>>;
}


