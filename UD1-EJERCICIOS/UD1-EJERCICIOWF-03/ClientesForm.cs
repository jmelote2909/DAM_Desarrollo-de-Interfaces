using System;
using System.Collections.Generic;
using System.Windows.Forms;
using Newtonsoft.Json;
using System.IO;

namespace UD1_EJERCICIOWF_03
{
    public partial class ClientesForm : Form
    {

        public List<Cliente> ListaClientes;
        public ClientesForm()
        {
            InitializeComponent();
        }

        private void ClientesForm_Load(object sender, EventArgs e)
        {
            //VAMOS A INICIALIZAR LA LISTA DE CLIENTES
            ListaClientes = new List<Cliente>()
            {

                new Cliente() { CodigoCliente = "343214", NombreCliente = "Juan", ApellidosCliente = "Pérez", FechaNacimiento = new DateTime(1990, 5, 15), Ciudad = "Madrid", Telefono = "123456789" },
                new Cliente() { CodigoCliente = "413241241", NombreCliente = "María", ApellidosCliente = "García", FechaNacimiento = new DateTime(1985, 8, 20), Ciudad = "Barcelona", Telefono = "987654321" },
                new Cliente() { CodigoCliente = "21324", NombreCliente = "Pedro", ApellidosCliente = "López", FechaNacimiento = new DateTime(1995, 3, 10), Ciudad = "Valencia", Telefono = "456789123" }

            };
            clienteBindingSource.DataSource = ListaClientes;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {

            //VALIDAMOS QUE TODOS LOS CAMPOS ESTÉN COMPLETOS
            if (txtCodigo.Text.Trim() == "" || txtNombre.Text.Trim() == "" || txtApellidos.Text.Trim() == "" || cbCiudad.Text.Trim() == "" || txtTelf.Text.Trim() == "")
            {
                MessageBox.Show("Por favor, complete todos los campos antes de añadir un cliente.");
                return;
            }

            //VALIDAMOS QUE EL CÓDIGO DEL CLIENTE NO ESTÉ REPETIDO
            foreach (Cliente clienteEnLista in ListaClientes)
            {
                if (clienteEnLista.CodigoCliente.ToString() == txtCodigo.Text)
                {
                    MessageBox.Show("Ya existe un cliente con ese código. Por favor, utilice un código diferente.");
                    return;
                }
            }

            //CREAMOS UN NUEVO OBJETO CLIENTE Y LO AÑADIMOS A LA LISTA
            try
            {

                Cliente c = new Cliente();

                c.CodigoCliente = txtCodigo.Text;
                c.NombreCliente = txtNombre.Text;
                c.ApellidosCliente = txtApellidos.Text;
                c.FechaNacimiento = dtpFecha.Value;
                c.Ciudad = cbCiudad.Text;
                c.Telefono = txtTelf.Text;

                ListaClientes.Add(c);
                clienteBindingSource.DataSource = null;
                clienteBindingSource.DataSource = ListaClientes;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error en el añadido: " + ex.Message);
            }

            // RESTABLECEMOS LOS CAMPOS DEL FORMULARIO A SU ESTADO INICIAL
            LimpiarCampos();

        }

        private void btnMod_Click(object sender, EventArgs e)
        {

            //VALIDAMOS QUE TODOS LOS CAMPOS ESTÉN COMPLETOS
            if (txtCodigo.Text.Trim() == "" || txtNombre.Text.Trim() == "" || txtApellidos.Text.Trim() == "" || cbCiudad.Text.Trim() == "" || txtTelf.Text.Trim() == "")
            {
                MessageBox.Show("Por favor, seleccione un cliente de la lista antes de intentar modificarlo.");
                return;
            }

            //BUSCAMOS EL CLIENTE EN LA LISTA Y LO MODIFICAMOS
            foreach (Cliente c in ListaClientes)
            {
                if (c.CodigoCliente == txtCodigo.Text.Trim())
                {
                    c.NombreCliente = txtNombre.Text;
                    c.ApellidosCliente = txtApellidos.Text;
                    c.FechaNacimiento = dtpFecha.Value;
                    c.Ciudad = cbCiudad.Text;
                    c.Telefono = txtTelf.Text;

                    clienteBindingSource.ResetBindings(false);   // refresca el grid
                                                                 // RESTABLECEMOS LOS CAMPOS DEL FORMULARIO A SU ESTADO INICIALº
                    // aquí vacías los campos (lo mismo que en Añadir)
                    LimpiarCampos();
                    return;
                }
            }

            MessageBox.Show("No se encontró el cliente.");

        }

        private void dgvClientes_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            txtCodigo.Enabled = false; // Deshabilita el TextBox de código para que no se pueda modificar

            int posicion = e.RowIndex;

            foreach (Cliente cliente in ListaClientes)
            {
                if (ListaClientes.IndexOf(cliente) == posicion)
                {
                    txtCodigo.Text = cliente.CodigoCliente;
                    txtNombre.Text = cliente.NombreCliente;
                    txtApellidos.Text = cliente.ApellidosCliente;
                    dtpFecha.Value = cliente.FechaNacimiento;
                    cbCiudad.Text = cliente.Ciudad;
                    txtTelf.Text = cliente.Telefono;
                }
            }

        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {

            //VALIDAMOS QUE TODOS LOS CAMPOS ESTÉN COMPLETOS
            if (txtCodigo.Text.Trim() == "" || txtNombre.Text.Trim() == "" || txtApellidos.Text.Trim() == "" || cbCiudad.Text.Trim() == "" || txtTelf.Text.Trim() == "")
            {
                MessageBox.Show("Por favor, seleccione un cliente de la lista antes de intentar eliminarlo.");
                return;
            }

            //BUSCAMOS EL CLIENTE EN LA LISTA Y LO ELIMINAMOS
            foreach (Cliente c in ListaClientes)
            {
                if (c.CodigoCliente == txtCodigo.Text.Trim())
                {
                    ListaClientes.Remove(c);
                    clienteBindingSource.ResetBindings(false);   // refresca el grid
                                                                 // RESTABLECEMOS LOS CAMPOS DEL FORMULARIO A SU ESTADO INICIALº
                                                                 // aquí vacías los campos (lo mismo que en Añadir)
                    LimpiarCampos();
                    return;
                }
            }

            MessageBox.Show("No se encontró el cliente.");

        }

        private void LimpiarCampos()
        {
            txtCodigo.Text = "";
            txtNombre.Text = "";
            txtApellidos.Text = "";
            dtpFecha.Value = DateTime.Now;
            cbCiudad.SelectedIndex = -1;
            txtTelf.Text = "";
            txtCodigo.Enabled = true;
        }

        private void btnGuardarJSON_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Convertir la lista de clientes a texto JSON
                string json = JsonConvert.SerializeObject(ListaClientes, Formatting.Indented);

                // 2. Escribirlo en un archivo
                File.WriteAllText("clientes.json", json);

                MessageBox.Show("Clientes guardados exitosamente en el archivo JSON.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message, "Error");
            }
        }

        private void btnCargarJSON_Click(object sender, EventArgs e)
        {
            try
            {
                // 0. Si todavía no se ha guardado nunca, el archivo no existe
                if (!File.Exists("clientes.json"))
                {
                    MessageBox.Show("No existe el archivo clientes.json. Guarda primero.", "Error");
                    return;
                }

                // 1. Leer el texto del archivo
                string json = File.ReadAllText("clientes.json");

                // 2. Convertir el texto JSON en una lista de clientes
                List<Cliente> cargados = JsonConvert.DeserializeObject<List<Cliente>>(json);

                // 3. Vaciar la lista actual y meter los cargados
                ListaClientes.Clear();
                if (cargados != null)
                    ListaClientes.AddRange(cargados);

                // 4. Refrescar el grid y vaciar los campos
                clienteBindingSource.ResetBindings(false);
                LimpiarCampos();

                MessageBox.Show("Clientes cargados exitosamente desde el archivo JSON.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar: " + ex.Message, "Error");
            }
        }
    }
}
