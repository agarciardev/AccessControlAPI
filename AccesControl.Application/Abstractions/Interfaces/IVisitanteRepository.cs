using AccessControl.Application.DTOs;
using AccessControl.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccessControl.Application.Abstractions.Interfaces
{
    public interface IVisitanteRepository
    {
        Task<VisitanteDTO> GetVisitanteByIdAsync(Guid Id);
        Task<IReadOnlyList<VisitanteDTO>> GetVisitantesByDateAsync(DateTime fechaInicio, DateTime fechaFin);
        Task<Visitante> BuscarVisitanteAsync(string parametro);

        Task<Guid> CrearVisitanteAsync(Visitante visitante);
        Task<bool> ActualizarVisitanteAsync(Guid Id, Visitante visitante);

    }
}
