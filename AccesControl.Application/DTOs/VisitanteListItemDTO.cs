using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccessControl.Application.DTOs
{
    public class VisitanteListItemDTO
    {
        public Guid Id { get; set; }
        public string FullName { get; set; }
        public string IdentityDocument { get; set; }

    }
}
