using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UD3_EJEMPLO3_PERSISTENCIA
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            // CARGAMOS LOS DATOS DE LA CONFIGURACION DE NUESTRA APLICACION
            this.BackColor = Properties.Settings.Default.colorBack;
            txtUser.Text = Properties.Settings.Default.user;

        }

        private void btnColor_Click(object sender, EventArgs e)
        {
            // MOSTRAMOS EL DIALOGO DEL COLOR Y LO ASIGNAMOS A NUESTRO FORMULARIO
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                this.BackColor = colorDialog1.Color;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // GUARDAMOS EL COLOR DE FONDO Y EL USUARIO EN NUESTRA VARIABLE DE CONFIGURACION
            Properties.Settings.Default.colorBack = this.BackColor;
            Properties.Settings.Default.user = this.txtUser.Text;

            // GUARDAMOS EL CAMBIO CON SAVE()
            Properties.Settings.Default.Save();
        }
    }
}
