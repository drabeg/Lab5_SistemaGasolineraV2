using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace drabeg_Forms_21_03
{
    //Clase que representa una venta
    public class Venta
    {
        public Cliente Cliente { get; set; }
        public Combustible Combustible { get; set; }
        public double Cantidad { get; set; }

        //Para calcular el total de la venta
        public double CalcularTotal()
        {
            return Cantidad * Combustible.Precio;
        }

        //Genera el resumen
        public string ObtenerResumen()
        {
            return "====== FACTURA ======" +
               "\nCliente: " + Cliente.NombreCompleto() +
               "\nNIT: " + Cliente.Nit +
               "\nDirección: " + Cliente.Direccion +
               "\nTeléfono: " + Cliente.Telefono +
               "\n---------------------" +
               "\nCombustible: " + Combustible.Tipo +
               "\nCantidad: " + Cantidad + " " + Combustible.Unidad +
               "\nPrecio: Q" + Combustible.Precio +
               "\n---------------------" +
               "\nTOTAL: Q" + CalcularTotal() +
               "\nFecha: " + DateTime.Now +
               "\n=====================";
        }
    }
}
