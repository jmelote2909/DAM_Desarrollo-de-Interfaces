using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UD1_EJ2_CLASE
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Worker worker1 = new Worker("Juan");
            worker1.Name = "Juan";
            worker1.Salary = 0;
            Console.WriteLine($"Nombre del trabajador: {worker1.Name} y su salario es: {worker1.Salary}");

        }
    }
}
