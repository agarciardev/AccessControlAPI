using MediatR;
using ErrorOr;
using AccessControl.Application.Abstractions.Interfaces;

namespace AccessControl.Application.Features.Visitas.Commands.CheckInVisita
{
    public class CheckinVisitaCommandHandler : IRequestHandler<CheckinVisitaCommand, ErrorOr<bool>>
    {
        private readonly IUnitOfWork _unitOfWork;
        public CheckinVisitaCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<ErrorOr<bool>> Handle(CheckinVisitaCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var visita = await _unitOfWork.Visita.GetByIdAsync(request.VisitaId);
                if (visita is null)
                {
                    return Error.NotFound(description: "Visita no encontrada.");
                }

                visita.CheckIn();

                await _unitOfWork.Visita.CheckInVisitaAsync(visita);
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                return true;
            }
            catch (Exception ex)
            {
                return Error.Unexpected(
                    "UnexpectedError",
                    $"Se produjo un error inesperado al registrar el check-in de la visita con ID {request.VisitaId}: {ex.Message}"
                    );
            }
        }
    }
}
