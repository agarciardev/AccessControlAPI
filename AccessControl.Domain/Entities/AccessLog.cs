using AccessControl.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccessControl.Domain.Entities
{
    public class AccessLog: BaseEntity
    {
        public Guid VisitaId { get; set; }
        public Guid PerformedBy { get; set; }
        public string Action { get; set; }
        public DateTime OccuredAt { get; set; }

        protected AccessLog() { }

        public AccessLog(Guid visitaId, Guid performedBy, string action, DateTime occuredAt)
        {
            VisitaId = visitaId;
            PerformedBy = performedBy;
            Action = action;
            OccuredAt = occuredAt;
        }
    }
}
