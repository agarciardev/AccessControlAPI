using AccessControl.Domain.Common;
using AccessControl.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccessControl.Domain.Entities
{
    public class Visita:BaseEntity
    {
        public Guid HostId { get; set; }
        public Guid? ApprovedById { get; set; }
        public DateTime? ApprovedAt { get; set; }
        public Guid CreatedById { get; set; }
        public Guid VisitanteId { get; set; }
        public DateTime EntryTime { get; set; }
        public DateTime? ExitTime { get; set; }
    
        public EstatusVisita Status { get; set; }
        public string Description { get; set; }
      

        protected Visita() { }

        public Visita(Guid hostId, Guid? approvedById, DateTime? approvedAt, Guid createdById, Guid visitanteId, DateTime entryTime, DateTime? exitTime, EstatusVisita status, string description)
        {
            HostId = hostId;
            ApprovedById = approvedById;
            ApprovedAt = approvedAt;
            CreatedById = createdById;
            VisitanteId = visitanteId;
            EntryTime = entryTime;
            ExitTime = exitTime;
            Status = status;
            Description = description;
        }

        public void Approve(Guid approvedById)
        {
            if (Status != EstatusVisita.Pendiente)
                throw new InvalidOperationException("Solo visitas pendientes pueden aprobarse.");

            ApprovedById = approvedById;
            ApprovedAt = DateTime.UtcNow;
            Status = EstatusVisita.Aprobada;
            Touch();
        }

        public void CheckIn()
        {
            if (Status != EstatusVisita.Aprobada)
                throw new InvalidOperationException("Solo visitas aprobadas pueden hacer Check-In.");

            Status = EstatusVisita.CheckIn;
            Touch();
        }

        public void CheckOut()
        {
            if (Status != EstatusVisita.CheckIn)
                throw new InvalidOperationException("Solo visitas con Check-In pueden hacer Check-Out.");

            ExitTime = DateTime.UtcNow;
            Status = EstatusVisita.CheckOut;
            Touch();
        }

        public void Cancel()
        {
            if (Status == EstatusVisita.CheckOut)
                throw new InvalidOperationException("No se puede cancelar una visita finalizada.");

            Status = EstatusVisita.Cancelada;
            Touch();
        }

    }
}
