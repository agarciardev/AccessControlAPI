using AccessControl.Application.Abstractions.Interfaces;
using AccessControl.Domain.Enums;
using ErrorOr;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccessControl.Application.Features.Visitas.Commands.ReprogramarVisita
{
    public class ReprogramarVisitaCommandHandler:IRequestHandler<ReprogramarVisitaCommand, ErrorOr<bool>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public ReprogramarVisitaCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ErrorOr<bool>> Handle(ReprogramarVisitaCommand request, CancellationToken cancellationToken)
        {
            try
            {
               var visita = await _unitOfWork.Visita.GetByIdAsync(request.VisitaId);
                if (visita == null)
                {
                    return Error.NotFound(
                        "",
                        ""
                        );
                }

                visita.Status = EstatusVisita.Reprogramada;
                visita.EntryTime = request.EntryTime;

                await _unitOfWork.Visita.ReprogramarVisitaAsync( visita );
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                return true;
               
            }
            catch (Exception ex)
            {
                return Error.Unexpected(
                    "UnexpectedError",
                    $"Ha ocurrido un error inesperado: {ex.Message}"
                    );
            }
        }
    }
}
