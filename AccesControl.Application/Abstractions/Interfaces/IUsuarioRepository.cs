using AccessControl.Application.DTOs;
using AccessControl.Domain.Entities;
using AccessControl.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccessControl.Application.Abstractions.Interfaces
{
    public interface IUsuarioRepository
    {
        Task<Guid> CrearUsuarioAsync(Usuario usuario);
        Task<bool> CambiarRolUsuario(Guid Id, UserRole Role);

        Task<IReadOnlyList<UsuarioDTO>> GetUsuarios();
        Task<UsuarioDTO> GetUsuarioById(Guid id);

        string GetPasswordHash(string password);
    }
}
