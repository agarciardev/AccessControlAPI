using AccessControl.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccessControl.Application.Abstractions.Interfaces
{
    public interface IVisitaRepository
    {
        Task<Visita> GetByIdAsync(Guid Id);
        Task<IReadOnlyList<Visita>> GetVisitasAsync();
        Task<IReadOnlyList<Visita>> GetVisitasByHost(Guid HostId);
        Task<IReadOnlyList<Visita>> GetVisitasByDate(DateTime FechaInicio, DateTime FechaFin);
        Task<bool> CrearVisitaAsync(Visita visita);
        Task<bool> CancelarVisitaAsync(Visita visita);
        Task<bool> CheckInVisitaAsync (Visita visita);
        Task<bool> CheckOutVisitaAsync (Visita visita);
        Task<bool> AprobarVisitaAsync (Visita visita);
        Task<bool> ReprogramarVisitaAsync (Visita visita);
    }
}
