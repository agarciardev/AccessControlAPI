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
      

    }
}
