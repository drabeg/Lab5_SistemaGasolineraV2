using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace drabeg_Forms_21_03
{
    public class Abarrote
    {
        public string Nombre { get; set; }
        public double Precio { get; set; }

        public Abarrote(string nombre, double precio)
        {
            Nombre = nombre;
            Precio = precio;
        }
    }
}
