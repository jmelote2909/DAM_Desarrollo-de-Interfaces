using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UD3_EJ2_BIBLIOTECA
{
    public partial class UserControl1: UserControl
    {
        public string CodigoPostal { get; set; } = "";
        private string[] codigos = { "28001", "08001", "41001", "29001", "50001", "14900", "14007", "25002", "48031", "46052", "27018", "50301", "14790", "18907" };

        public UserControl1()
        {
            InitializeComponent();
            cbCodigos.SelectedIndex = 0;
            CodigoPostal = cbCodigos.SelectedItem.ToString();
        }

        public void BuscarCodigoPostal()
        {
            lbCodigos.Items.Clear();
            string busqueda = txtCodigo.Text.Trim();

            foreach (string c in codigos)
            {
                if (c.Contains(busqueda))
                {
                    lbCodigos.Items.Add(c);
                }
            }

            if (lbCodigos.Items.Count == 0)
            {
                cbCodigos.SelectedIndex = -1;
                CodigoPostal = "";
                MessageBox.Show("El código postal no es válido", "Error", MessageBoxButtons.OK);
            }
            else
            {
                lbCodigos.SelectedIndex = 0;
            }
        }

        public bool ValidarCodigoPostal()
        {
            string busqueda = txtCodigo.Text.Trim();
            bool encontrado = false;

            if (busqueda != "")
            {
                foreach (string c in codigos)
                {
                    if (c.Contains(busqueda))
                    {
                        encontrado = true;
                    }
                }

                if (!encontrado)
                {
                    MessageBox.Show("El código postal no es válido", "Error", MessageBoxButtons.OK);
                    return false;
                }
            }

            if (cbCodigos.SelectedItem == null || CodigoPostal == "")
            {
                MessageBox.Show("Debe seleccionar un código postal válido", "Error", MessageBoxButtons.OK);
                return false;
            }

            return true;
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            BuscarCodigoPostal();
        }

        private void lbCodigos_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lbCodigos.SelectedItem != null)
            {
                cbCodigos.SelectedItem = lbCodigos.SelectedItem;
                CodigoPostal = lbCodigos.SelectedItem.ToString();
            }
        }

        private void cbCodigos_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbCodigos.SelectedItem != null)
            {
                CodigoPostal = cbCodigos.SelectedItem.ToString();
            }
        }
    }
}
