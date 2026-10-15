using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace UD1_EJERCICIOS
{
    internal class Atraccion
    {

        public string Nombre { get; set; }
        public int EdadMinima { get; set; }
        public int AlturaMinima { get; set; }
        public double Precio { get; set; }

        public Atraccion(string nombre, double precio, int edadMinima, int alturaMinima)
        {
            Nombre = nombre;
            EdadMinima = edadMinima;
            AlturaMinima = alturaMinima;
            Precio = precio;
        }

        public virtual bool AdmitirVisitante(int edad, int altura)
        {
            if (edad >= EdadMinima && altura >= AlturaMinima)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

    }
}