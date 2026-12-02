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
    public partial class Almanzara : Form
    {
        // DECLARAMOS VARIABLES PARA LOS FORMULARIOS HIJOS
        private Form aceitunasForm, produccionForm;

        public Almanzara()
        {
            InitializeComponent();
        }

        private void salirDeLaAplicaciónToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void aceitunasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (aceitunasForm == null)
            {
                aceitunasForm = new Aceitunas();
                aceitunasForm.MdiParent = this;
                aceitunasForm.Show();

            }
            else{
                aceitunasForm.Visible = true;
            }

            if (produccionForm != null && produccionForm.Visible)
            {
                produccionForm.Visible = false;
            }

        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {

        }

        private void Almanzara_Load(object sender, EventArgs e)
        {
            // PROPIEDAD PARA ACTIVAR LOS ATAJOS DEL TECLADO
            this.KeyPreview = true;
        }

        private void Almanzara_KeyDown(object sender, KeyEventArgs e)
        {
            // SI PULSAMOS LA COMBINACION CTRL + A, SE ABRIRA EL FORMULARIO DE ACEITUNAS
            if (e.Control && e.KeyCode == Keys.A)
            {
                aceitunasToolStripMenuItem_Click(sender, e);
            }
            // SI PULSAMOS LA COMBINACION CTRL + P, SE ABRIRA EL FORMULARIO DE PRODUCCION
            if (e.Control && e.KeyCode == Keys.P)
            {
                producciónToolStripMenuItem_Click(sender, e);
            }
        }

        private void aceitunasToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            aceitunasToolStripMenuItem_Click(sender, e);
        }

        private void producciónToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            producciónToolStripMenuItem_Click(sender, e);
        }

        private void producciónToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (produccionForm == null)
            {
                produccionForm = new Produccion();
                produccionForm.MdiParent = this;
                produccionForm.Show();
            }
            else
            {
                produccionForm.Visible = true;
            }

            if (aceitunasForm != null && aceitunasForm.Visible)
            {
                aceitunasForm.Visible = false;
            }
        }
    }
}
