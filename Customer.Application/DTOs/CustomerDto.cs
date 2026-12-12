using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Customer.Application.DTOs
{
    public class CustomerDto
    {
        public int Id { get; set; }

        public string Nombre { get; set; }

        public string Email { get; set; }

        public AddressDto Direccion { get; set; }

        public DateTime FechaRegistro { get; set; }
    }
}
