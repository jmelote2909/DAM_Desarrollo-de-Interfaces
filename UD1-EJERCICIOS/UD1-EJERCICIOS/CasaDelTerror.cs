using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UD1_EJERCICIOS
{
    internal class CasaDelTerror : Atraccion
    {
        public int NivelDeMiedo { get; set; }
        public CasaDelTerror(string nombre, double precio, int edadMinima, int alturaMinima, int nivelDeMiedo) : base(nombre, precio, edadMinima, alturaMinima)
        {
            NivelDeMiedo = nivelDeMiedo;
        }

        public override bool AdmitirVisitante(int edad, int altura)
        {
            if (base.AdmitirVisitante(edad, altura))
            {
                Console.WriteLine($"Casa del Terror: ¡Prepárate para un nivel de miedo de {NivelDeMiedo}!");
                Console.WriteLine("El visitante puede disfrutar de la casa del terror.");
                return true;
            }
            else
            {
                Console.WriteLine("El visitante no puede disfrutar de la casa del terror.");
                return false;
            }
        }

    }
}
