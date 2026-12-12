using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Customer.Application.DTOs
{
    public class AddressDto
    {
        public int Numero { get; set; }

        public string Calle { get; set; }

        public string Ciudad { get; set; }

        public string Provincia { get; set; }
    }
}
