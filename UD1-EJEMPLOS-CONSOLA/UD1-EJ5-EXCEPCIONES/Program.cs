using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UD1_EJ5_EXCEPCIONES
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                //creacion de un fichero de texto
                string pathfile = @"C:\ficheros\fichero1.txt";
                StreamWriter myfile = File.CreateText(pathfile);
                myfile.WriteLine("Ejemplo de excepciones del tema 1");
                myfile.WriteLine("Ejemplo 5. Miercoles 23 de septiembre 2026");
                myfile.Close();

                StreamReader fileReader = File.OpenText(pathfile);
                string text = fileReader.ReadToEnd();
                Console.WriteLine(text);

            }
            catch (FileNotFoundException ex)
            {
                Console.WriteLine("Error: No se ha encontrado el fichero. " + ex.Message);
            }
            catch (UnauthorizedAccessException ex)
            {
                Console.WriteLine("Error: No tiene permisos para acceder al fichero. " + ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {
                Console.WriteLine("Se ejecuta este codigo siempre");

            }
        }
    }
}
