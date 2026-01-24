using MediatR;
using ErrorOr;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AccessControl.Domain.Entities;

namespace AccessControl.Application.Features.Visitantes.Commands.CrearVisitante
{
    public record CrearVisianteCommand(
        string Name,
        string LastName,
        string IdentityDocument,
        string Telephone,
        string Email
        ):IRequest<ErrorOr<Guid>>;
}
