using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EXAMEN3_MUESTRA_WF
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (txtNombre.Text == "" || userControl11.Resultado == "")
            {
                MessageBox.Show("Todos los campos son necesarios", "Error", MessageBoxButtons.OK);
                return;
            }

            if (dtpFecha.Value.Date > DateTime.Today)
            {
                MessageBox.Show("La fecha de la consulta no puede ser posterior a hoy", "Error", MessageBoxButtons.OK);
                return;
            }

            string linea = dtpFecha.Value.ToString("dd/MM/yyyy") + " - " + txtNombre.Text + " - " + userControl11.Resultado;
            lstHistorial.Items.Add(linea);
            lblContador.Text = "Consultas guardadas: " + lstHistorial.Items.Count;

            MessageBox.Show("Consulta guardada correctamente", "Confirmación", MessageBoxButtons.OK);
            txtNombre.Text = "";
        }
    }
}
