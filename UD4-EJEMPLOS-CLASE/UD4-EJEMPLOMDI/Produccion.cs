using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UD4_EJEMPLOMDI
{
    public partial class Produccion : Form
    {

        private decimal total = 0;

        public Produccion()
        {
            InitializeComponent();
        }

        private void btnAnadir_Click(object sender, EventArgs e)
        {
            // OBTENER LA FECHA DEL CALENDARIO

            if (nudKilos.Value != 0)
            {
                var fecha = mCalendarProd.SelectionStart.ToShortDateString();

                // OBTENER EL NUMERO DE KILOS INTRODUCIDO POR EL USUARIO

                var kilos = nudKilos.Value;

                // GUARDAR LOS DATOS EN EL LISTBOX

                lbKilos.Items.Add($"{fecha} - {kilos} kg.");

                // ACTUALIZAR EL TOTAL DE KILOS

                total += kilos;
                lblTotal.Text = $"Total: {total} kg.";

                // LIMPIAR LOS CAMPOS DE ENTRADA

                nudKilos.Value = 0;
            }
            else
            {
                MessageBox.Show("Kilos no puede ser");
            }

        }
    }
}
