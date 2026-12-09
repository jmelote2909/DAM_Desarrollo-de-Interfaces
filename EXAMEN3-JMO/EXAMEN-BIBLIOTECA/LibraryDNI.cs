using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EXAMEN_BIBLIOTECA
{
    public partial class LibraryDNI: UserControl
    {

        public string dni { get; private set; } = "";
        public LibraryDNI()
        {
            InitializeComponent();
            cbLetra.Enabled = false;
            txtDNI.TextChanged += TxtDNI_TextChanged;
        }

        private void TxtDNI_TextChanged(object sender, EventArgs e)
        {
            dni = "";
            cbLetra.SelectedIndex = -1;
        }

        private void btnCalcularLetra_Click(object sender, EventArgs e)
        {
            if (txtDNI.Text.Length != 8)
            {
                dni = "";
                cbLetra.SelectedIndex = -1;
                MessageBox.Show("Tiene que tener exactamente 8 dígitos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            foreach (char c in txtDNI.Text)
            {
                if (!char.IsDigit(c))
                {
                    dni = "";
                    cbLetra.SelectedIndex = -1;
                    MessageBox.Show("No puede haber nada que no sean dígitos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            UInt64 n = UInt64.Parse(txtDNI.Text);
            int restoInt = (int)(n % 23);
            cbLetra.SelectedIndex = restoInt;

            dni = txtDNI.Text + cbLetra.SelectedItem;
        }
    }
}
