using AccessControl.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccessControl.Application.DTOs
{
    public class VisitaDTO
    {
        public Guid Id { get; set; }
        public Guid? HostId { get; set; }
        public Guid? VisitanteId { get; set; }
        public Guid? ApprobedById { get; set; }
        public DateTime EntryTime { get; set; }
        public DateTime? ExitTime { get; set; }
        public EstatusVisita Status { get; set; }
        public string Description { get; set; }
    }
}
