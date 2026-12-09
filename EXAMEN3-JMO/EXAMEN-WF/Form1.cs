using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EXAMEN_WF
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            gbDNI.Visible = false;
        }

        private void btnMostrarDNI_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(libraryDNI1.dni))
            {
                MessageBox.Show("Primero debes introducir un DNI válido y calcular su letra.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            lblDNI.Text = libraryDNI1.dni;
            gbDNI.Visible = true;
        }

        private void btnOcultar_Click(object sender, EventArgs e)
        {
            gbDNI.Visible = false;
        }
    }
}
