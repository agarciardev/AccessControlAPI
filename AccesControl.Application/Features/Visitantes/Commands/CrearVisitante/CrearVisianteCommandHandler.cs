using MediatR;
using ErrorOr;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AccessControl.Application.Abstractions.Interfaces;
using AccessControl.Domain.Entities;

namespace AccessControl.Application.Features.Visitantes.Commands.CrearVisitante
{
    public class CrearVisianteCommandHandler:IRequestHandler<CrearVisianteCommand, ErrorOr<Guid>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CrearVisianteCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ErrorOr<Guid>> Handle(CrearVisianteCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var visitante = new Visitante(
                    request.Name,
                    request.LastName,
                    request.IdentityDocument,
                    request.IdentityDocument,
                    request.Email
                    );

                var response = await _unitOfWork.Visitante.CrearVisitanteAsync( visitante );
                await _unitOfWork.SaveChangesAsync( cancellationToken );

                if(response == Guid.Empty)
                {
                    return Error.Failure(
                        "Error",
                        "Error al crear visitante" 
                        );
                }

                return response;
            }
            catch (Exception ex)
            {

                return Error.Unexpected(
                    "UnexpectedError",
                    $"Error inesperado: {ex.Message}"
                    );
            }
        }
    }
}
