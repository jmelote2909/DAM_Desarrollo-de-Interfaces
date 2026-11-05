using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UD1_EJERCICIOWF_03
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void lkLblClientesGimnasio_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            //IR A LA PANTALLA DE CLIENTES
            ClientesForm clientesForm = new ClientesForm();
            clientesForm.ShowDialog();
        }

        private void lkLblActs_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            //IR A LA PANTALLA DE ACTIVIDADES
            ActividadesForm actividadesForm = new ActividadesForm();
            actividadesForm.ShowDialog();
        }
    }
}