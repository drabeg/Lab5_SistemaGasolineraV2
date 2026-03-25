using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace drabeg_Forms_21_03
{
    //Clase para guardar los datos del cliente
    public class Cliente
    {
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Telefono { get; set; }

        // NUEVO para la versión 2.0
        public string Nit { get; set; }
        public string Direccion { get; set; }

        public string NombreCompleto()
        {
            return Nombre + " " + Apellido;
        }
    }
}
