using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UD1_EJ2_CLASE
{
    internal class Worker
    {
        public String Name { get; set; }
        private double _salary;
        public Double Salary 
        { 
            //get { return Salary}
            get => _salary;
            set
            {
                if (value <= 0)
                {
                    Console.WriteLine("El salario no puede ser negativo Ponemos 0");
                    _salary = 0;
                }
                else
                {
                    _salary = value;
                }
            }
        }

        //Constructor

        public Worker(String name)
        {
            this.Name = name;
        }
    }
}
