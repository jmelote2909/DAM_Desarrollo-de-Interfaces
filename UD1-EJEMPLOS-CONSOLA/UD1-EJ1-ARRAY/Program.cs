
using System;
using System.Reflection;

namespace UD1_EJ1_ARRAY
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Declaracion de variables
            String[] people = new String[3];
            int count = 0;

            // Pedimos al usuario datos de entrada
            while (count < people.Length)
            {
                //Console.WriteLine("Introduce la palabra numero " + (count + 1));
                Console.WriteLine($"Introduce la palabra numero {count + 1}: ");
                people[count] = Console.ReadLine();
                count++;
            }
            
            // Mostramos los datos de nuevo
            foreach (String person in people)
            {
                Console.WriteLine(person);
            }

        }
    }
}