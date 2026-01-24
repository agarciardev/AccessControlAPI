using AccessControl.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccessControl.Application.Abstractions.Interfaces
{
    public interface IAccessLogRepository
    {
        Task<IReadOnlyList<AccessLog>> GetAccessLogPorVisita(Guid visita);
        
        Task<bool> RegistrarAccessLog(AccessLog accessLog);
    }
}
