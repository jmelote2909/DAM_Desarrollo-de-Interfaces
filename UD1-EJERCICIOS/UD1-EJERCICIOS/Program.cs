using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UD1_EJERCICIOS
{
    internal class Program
    {
        static void Main(string[] args)
        {

            CasaDelTerror casa = new CasaDelTerror("Casa del Terror", 5.5, 14, 130, 8);

            Console.WriteLine("CASA DEL TERROR DE LA FERIA DE CÓRDOBA");
            Console.WriteLine("---------------------------------------");
            Console.WriteLine("Escribe la edad del visitante: ");
            int edad = int.Parse(Console.ReadLine());
            Console.WriteLine("Escribe la estatura del visitante (en cm): ");
            int estatura = int.Parse(Console.ReadLine());

            casa.AdmitirVisitante(edad, estatura);

        }
    }
}