using AccessControl.Domain.Common;
using AccessControl.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccessControl.Domain.Entities
{
    public class Usuario : BaseEntity
    {
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public UserRole Role { get; set; }

        protected Usuario() { }

        public Usuario(string email, string passwordHash, UserRole role)
        {
            Email = email;
            PasswordHash = passwordHash;
            Role = role;
        }

        public void ChangeRole(UserRole role)
        {
            Role = role;
            Touch();
        }
    }
}
