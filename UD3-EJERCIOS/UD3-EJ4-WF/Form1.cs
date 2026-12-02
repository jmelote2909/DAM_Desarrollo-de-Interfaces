using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UD3_EJ4_WF
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCargar_Click(object sender, EventArgs e)
        {
            if (txtCliente.Text == "" || cbDestino.SelectedItem == null)
            {
                MessageBox.Show("Rellena nombre y destino mínimo", "Formulario Incompleto", MessageBoxButtons.OK);
            }
            else if (userControl11.DateEnd.Date < userControl11.DateFirst.Date)
            {
                MessageBox.Show("La fecha final no puede ser anterior a la fecha de inicio", "Error", MessageBoxButtons.OK);
            }
            else
            {
                lblClienteRes.Text = "Cliente: " + txtCliente.Text;
                lblDestinoRes.Text = "Destino: " + cbDestino.SelectedItem.ToString();
                lblPrecioRes.Text = "Precio: " + nudPrecio.Value;
                lblFechaInicioRes.Text = "Fecha Comienzo: " + userControl11.DateFirst;
                lblFechaFinRes.Text = "Fecha Final: " + userControl11.DateEnd;
                gbResumen.Visible = true;
            }
        }

        private void btnResetear_Click(object sender, EventArgs e)
        {
            txtCliente.Text = "";
            cbDestino.SelectedIndex = -1;
            nudPrecio.Value = 100;

            lblClienteRes.Text = "";
            lblDestinoRes.Text = "";
            lblPrecioRes.Text = "";
            lblFechaInicioRes.Text = "";
            lblFechaFinRes.Text = "";
            gbResumen.Visible = false;
        }
    }
}
