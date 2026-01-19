using AccessControl.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccessControl.Domain.Entities
{
    public class AccessLog
    {
        public int Id { get; set; }
        public Guid VisitaId { get; set; }
        public Guid PerformedBy { get; set; }
        public string Action { get; set; }
        public DateTime Timestamp { get; set; }
    }
}
