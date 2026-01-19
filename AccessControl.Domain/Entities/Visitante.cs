using AccessControl.Domain.Common;


namespace AccessControl.Domain.Entities
{
    public class Visitante: BaseEntity
    {
        public string Name { get; set; }
        public string LastName { get; set; }
        public string IdentityDocument { get; set; }
        public string Telephone { get; set; }
        public string Email { get; set; }

        protected Visitante() { }

        public Visitante(string name, string lastName, string identityDocument, string telephone, string email)
        {
            Name = name;
            LastName = lastName;
            IdentityDocument = identityDocument;
            Telephone = telephone;
            Email = email;
        }
    }
}
