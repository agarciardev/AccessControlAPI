using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccessControl.Application.Common.Interfaces
{
    public interface IUnitOfWork
    {
        IUsuarioRepository Usuario { get; }
        IVisitaRepository Visita { get; }
        IVisitanteRepository Visitante { get; }
        IAccessLogRepository AccessLog { get; }

        Task<int> SaveChangesAsync(CancellationToken cancellationToken);
    }
}
