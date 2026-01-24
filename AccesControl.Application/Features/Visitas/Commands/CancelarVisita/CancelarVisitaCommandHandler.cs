using AccessControl.Application.Abstractions.Interfaces;
using ErrorOr;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccessControl.Application.Features.Visitas.Commands.CancelarVisita
{
    public class CancelarVisitaCommandHandler: IRequestHandler<CancelarVisitaCommand, ErrorOr<bool>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CancelarVisitaCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ErrorOr<bool>> Handle(CancelarVisitaCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var visita = await _unitOfWork.Visita.GetByIdAsync(request.VisitaId);
                if (visita is null)
                {
                    return Error.NotFound(description: "Visita no encontrada.");
                }

               
               var cancel = await _unitOfWork.Visita.CancelarVisitaAsync(visita);

               await _unitOfWork.SaveChangesAsync(cancellationToken);


               return cancel;
            }
            catch (Exception ex)
            {
                return Error.Unexpected(
                    "UnexpectedError",
                    $"Se produjo un error inesperado al cancelar la visita con ID {request.VisitaId}: {ex.Message}"
                    );
            }
        }
    }
}
