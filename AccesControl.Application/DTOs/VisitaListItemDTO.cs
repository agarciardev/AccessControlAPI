using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccessControl.Application.DTOs
{
    public class VisitaListItemDTO
    {
       public Guid Id { get; set; }
       public DateTime EntryTime { get; set; }
       public string Status { get; set; }
       public string VisitorName { get; set; }
    }
}
