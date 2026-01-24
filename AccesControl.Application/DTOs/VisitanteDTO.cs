using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccessControl.Application.DTOs
{
    public class VisitanteDTO
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string LastName { get; set; }
        public string IdentityDocumet {  get; set; }
        public string Telephone { get; set; }
        public string Email { get; set; }
    }
}
