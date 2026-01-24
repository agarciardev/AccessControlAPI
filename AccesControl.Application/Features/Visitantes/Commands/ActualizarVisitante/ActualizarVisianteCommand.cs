using ErrorOr;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccessControl.Application.Features.Visitantes.Commands.ActualizarVisitante
{
   public record ActualizarVisianteCommand(
       Guid Id,
       string Name,
       string LastName,
       string Email,
       string Telephone,
       string IdentityDocument
       ):IRequest<ErrorOr<bool>>;
}
