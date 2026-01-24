using AccessControl.Application.Abstractions.Interfaces;
using AccessControl.Application.DTOs;
using ErrorOr;
using MediatR;


namespace AccessControl.Application.Features.Visitantes.Queries.GetVisitanteById
{
    public class GetVisitanteByIdQueryHandler:IRequestHandler<GetVisitanteByIdQuery, ErrorOr<VisitanteDTO>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetVisitanteByIdQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ErrorOr<VisitanteDTO>> Handle(GetVisitanteByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var visitante = await _unitOfWork.Visitante.GetVisitanteByIdAsync(request.Id);
                if (visitante == null)
                {
                    return Error.NotFound(description: $"El visitante con Id {request.Id} no fue encontrado.");
                }
                var visitanteDTO = new VisitanteDTO
                {
                    Id = visitante.Id,
                    Name = visitante.Name,
                    LastName = visitante.LastName,
                    IdentityDocumet = visitante.IdentityDocumet,
                    Telephone = visitante.Telephone,
                    Email = visitante.Email
                };
                return visitanteDTO;
            }
            catch (Exception ex)
            {

                return Error.Unexpected(
                    "UnexpectedError",
                    $"Ocurrió un error inesperado al obtener el visitante: {ex.Message}"
                    );
            }
        }
    }
}
