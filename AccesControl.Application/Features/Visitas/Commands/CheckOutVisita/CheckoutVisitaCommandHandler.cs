using MediatR;
using ErrorOr;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AccessControl.Application.Abstractions.Interfaces;

namespace AccessControl.Application.Features.Visitas.Commands.CheckOutVisita
{
    public class CheckoutVisitaCommandHandler : IRequestHandler<CheckoutVisitaCommand, ErrorOr<bool>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CheckoutVisitaCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ErrorOr<bool>> Handle(CheckoutVisitaCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var visita = await _unitOfWork.Visita.GetByIdAsync(request.VisitaId);
                if (visita is null)
                {
                    return Error.NotFound(description: "Visita no encontrada.");
                }

                visita.CheckOut();

                var checkout = await _unitOfWork.Visita.CheckOutVisitaAsync(visita);
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                return checkout;
            }
            catch (Exception ex)
            {
                return Error.Failure(description: ex.Message);
            }
        }
    }
}
