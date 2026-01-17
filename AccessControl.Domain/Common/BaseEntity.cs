using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccessControl.Domain.Common
{
    /// <summary>
    /// Clase base para todas las entidades del dominio.
    /// </summary>
    public abstract class BaseEntity
    {
        /// <summary>
        /// Identificador único de la entidad.
        /// </summary>
        public Guid Id { get; set; } = Guid.NewGuid();
        /// <summary>
        /// Fecha y hora de creación.
        /// </summary>
        public DateTime CreatedAt { get; set; }
        /// <summary>
        /// Fecha y hora de la última actualización.
        /// </summary>
        public DateTime? ActivityDate { get; set; }

    }
}
