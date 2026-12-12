using Customer.Domain.ValueObjects;

namespace Customer.Domain.Entities
{
    public class Customer
    {
        public int Id { get; set; }

        public string Nombre { get; set; }

        public string Email { get; set; }

        public Address Direccion { get; set; }

        public DateTime FechaRegistro { get; set; }

        public bool IsDeleted { get; set; }
    }
}
