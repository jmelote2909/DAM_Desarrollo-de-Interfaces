using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace UD1_EJERCICIO_02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Cliente> clientes = new List<Cliente>();

            int opcion = 0;
            do
            {
                Console.WriteLine("Menú del Gimnasio");
                Console.WriteLine("1. Dar de alta cliente");
                Console.WriteLine("2. Mostrar clientes");
                Console.WriteLine("3. Modificar clientes");
                Console.WriteLine("4. Eliminar clientes");
                Console.WriteLine("5. Borrar todos los clientes (Administrador)");
                Console.WriteLine("6. Guardar clientes en un archivo JSON");
                Console.WriteLine("7. Cargar clientes de un archivo JSON");
                Console.WriteLine("8. Salir");
                Console.Write("Seleccione una opción: ");

                string entrada = Console.ReadLine();
                if (!int.TryParse(entrada, out opcion))
                {
                    Console.WriteLine("Opción inválida. Por favor, introduzca un número.");
                    Console.WriteLine();
                    continue;
                }

                switch (opcion)
                {
                    case 1:
                        AltaCliente(clientes);
                        break;
                    case 2:
                        MostrarClientes(clientes);
                        break;
                    case 3:
                        ModificarCliente(clientes);
                        break;
                    case 4:
                        EliminarCliente(clientes);
                        break;
                    case 5:
                        BorrarTodosClientes(clientes);
                        break;
                    case 6:
                        GuardarClientesenJSON(clientes);
                        break;
                    case 7:
                        CargarClientesenJSON(clientes);
                        break;
                    case 8:
                        Console.WriteLine("Saliendo del programa...");
                        break;
                    default:
                        Console.WriteLine("Opción inválida. Por favor, seleccione una opción válida (1-8).");
                        break;
                }

                Console.WriteLine();

            } while (opcion != 8);
        }

        static void AltaCliente(List<Cliente> clientes)
        {
            Console.WriteLine("\n--- DAR DE ALTA CLIENTE ---");
            Console.WriteLine("\nIntroduce el código de cliente: ");
            string codigo = Console.ReadLine();

            Cliente existente = clientes.Find(c => c.CodigoCliente.Equals(codigo, StringComparison.OrdinalIgnoreCase));
            if (existente != null)
            {
                Console.WriteLine("Error: Ya existe un cliente con ese código.");
                return;
            }

            Console.WriteLine("Introduce el nombre del cliente: ");
            string nombre = Console.ReadLine();
            Console.WriteLine("Introduce los apellidos del cliente: ");
            string apellidos = Console.ReadLine();

            Cliente nuevoCliente = new Cliente(nombre, apellidos, codigo);
            clientes.Add(nuevoCliente);

            Console.WriteLine("Cliente dado de alta correctamente.");
        }

        static void MostrarClientes(List<Cliente> clientes)
        {
            Console.WriteLine("\n--- LISTA DE CLIENTES ---");

            if (clientes.Count == 0)
            {
                Console.WriteLine("No hay clientes registrados en el gimnasio.");
                return;
            }

            for (int i = 0; i < clientes.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {clientes[i]}");
            }
        }

        static void ModificarCliente(List<Cliente> clientes)
        {
            Console.WriteLine("\n--- MODIFICAR CLIENTE ---");

            if (clientes.Count == 0)
            {
                Console.WriteLine("No hay clientes registrados para modificar.");
                return;
            }

            Console.WriteLine("Introduce el código del cliente a modificar: ");
            string codigo = Console.ReadLine();

            Cliente cliente = clientes.Find(c => c.CodigoCliente.Equals(codigo, StringComparison.OrdinalIgnoreCase));
            if (cliente == null)
            {
                Console.WriteLine("No se encontró ningún cliente con ese código.");
                return;
            }

            Console.WriteLine($"Cliente actual: {cliente.Nombre} {cliente.Apellidos} (Código: {cliente.CodigoCliente})");

            Console.WriteLine("Introduce el nuevo nombre: ");
            string nuevoNombre = Console.ReadLine();
            Console.WriteLine("Introduce los nuevos apellidos: ");
            string nuevosApellidos = Console.ReadLine();

            cliente.Nombre = nuevoNombre;
            cliente.Apellidos = nuevosApellidos;

            Console.WriteLine("Cliente modificado correctamente.");
        }

        static void EliminarCliente(List<Cliente> clientes)
        {
            Console.WriteLine("\n--- ELIMINAR CLIENTE ---");

            if (clientes.Count == 0)
            {
                Console.WriteLine("No hay clientes registrados para eliminar.");
                return;
            }

            Console.WriteLine("Introduce el código del cliente a eliminar: ");
            string codigo = Console.ReadLine();

            Cliente cliente = clientes.Find(c => c.CodigoCliente.Equals(codigo, StringComparison.OrdinalIgnoreCase));
            if (cliente == null)
            {
                Console.WriteLine("No se encontró ningún cliente con ese código.");
                return;
            }

            clientes.Remove(cliente);
            Console.WriteLine("Cliente eliminado correctamente.");
        }

        static void BorrarTodosClientes(List<Cliente> clientes)
        {
            Console.WriteLine("\n--- BORRAR TODOS LOS CLIENTES (ADMINISTRADOR) ---");

            if (clientes.Count == 0)
            {
                Console.WriteLine("La lista de clientes ya está vacía.");
                return;
            }

            Console.Write("Introduce la contraseña de administrador: ");
            string password = Console.ReadLine();

            if (password == "admin")
            {
                Console.Write("¿Está seguro de que desea borrar TODOS los clientes? (s/n): ");
                string respuesta = Console.ReadLine();

                if (respuesta != null && respuesta.Trim().ToLower() == "s")
                {
                    clientes.Clear();
                    Console.WriteLine("Se han eliminado todos los clientes del sistema.");
                }
                else
                {
                    Console.WriteLine("Operación cancelada.");
                }
            }
            else
            {
                Console.WriteLine("Contraseña incorrecta. Permiso denegado.");
            }
        }
        
        static void GuardarClientesenJSON(List<Cliente> clientes)
        {
            Console.WriteLine("\n--- GUARDAR CLIENTES EN JSON ---");

            string nombreArchivo = PedirNombreArchivo();

            try
            {
                JavaScriptSerializer serializer = new JavaScriptSerializer();
                string json = serializer.Serialize(clientes);

                File.WriteAllText(nombreArchivo, json);

                Console.WriteLine($"Clientes guardados correctamente en '{nombreArchivo}'.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al guardar el archivo: {ex.Message}");
            }
        }
        
        static void CargarClientesenJSON(List<Cliente> clientes)
        {
            Console.WriteLine("\n--- CARGAR CLIENTES DESDE JSON ---");

            string nombreArchivo = PedirNombreArchivo();

            try
            {
                if (!File.Exists(nombreArchivo))
                {
                    Console.WriteLine($"El archivo '{nombreArchivo}' no existe.");
                    return;
                }

                string json = File.ReadAllText(nombreArchivo);

                JavaScriptSerializer serializer = new JavaScriptSerializer();
                List<Cliente> clientesCargados = serializer.Deserialize<List<Cliente>>(json);

                if (clientesCargados != null)
                {
                    clientes.Clear();
                    clientes.AddRange(clientesCargados);
                    Console.WriteLine($"Se han cargado correctamente {clientes.Count} cliente(s) desde '{nombreArchivo}'.");
                }
                else
                {
                    Console.WriteLine("El archivo no contenía datos válidos de clientes.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al cargar el archivo JSON: {ex.Message}");
            }
        }

        static string PedirNombreArchivo()
        {
            Console.WriteLine("Introduce el nombre del archivo (ej: clientes.json): ");
            string nombre = Console.ReadLine();

            if (!nombre.EndsWith(".json", StringComparison.OrdinalIgnoreCase))
            {
                nombre += ".json";
            }

            return nombre;
        }
    }
}
