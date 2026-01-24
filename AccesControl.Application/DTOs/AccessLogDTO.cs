using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccessControl.Application.DTOs
{
    public class AccessLogDTO
    {
        public Guid Id { get; set; }
        public Guid VisitaId { get; set; }
        public string Action { get; set; }
        public string PerformedBy { get; set; }
        public DateTime OccurredAt { get; set; }
    }
}
