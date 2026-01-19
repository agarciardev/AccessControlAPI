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
    }
}
