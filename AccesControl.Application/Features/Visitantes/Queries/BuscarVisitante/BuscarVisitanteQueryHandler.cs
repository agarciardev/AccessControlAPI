using AccessControl.Application.Abstractions.Interfaces;
using AccessControl.Application.DTOs;
using ErrorOr;
using MediatR;


namespace AccessControl.Application.Features.Visitantes.Queries.BuscarVisitante
{
    public class BuscarVisitanteQueryHandler:IRequestHandler<BuscarVisitanteQuery, ErrorOr<VisitanteDTO>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public BuscarVisitanteQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }   

        public async Task<ErrorOr<VisitanteDTO>> Handle(BuscarVisitanteQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var visitante = await _unitOfWork.Visitante.BuscarVisitanteAsync(request.parametro);

                if (visitante is null)
                {
                    return Error.NotFound(description: "Visitante no encontrado.");
                }
                var visitanteDTO = new VisitanteDTO
                {
                    Id = visitante.Id,
                    Name = visitante.Name,
                    LastName = visitante.LastName,
                    IdentityDocumet = visitante.IdentityDocument,
                    Email = visitante.Email,
                    Telephone = visitante.Telephone
                };
                return visitanteDTO;
            }
            catch (Exception ex)
            {

                return Error.Unexpected(
                    "UnexpectedError",
                    $"Se produjo un error inesperado al buscar el visitante: {ex.Message}"
                    );
            }
        }
    }
}
