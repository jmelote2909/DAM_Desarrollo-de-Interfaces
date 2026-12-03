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

        public string dni = "";
        public LibraryDNI()
        {
            InitializeComponent();
            cbLetra.Enabled = false;
        }

        private void btnCalcularLetra_Click(object sender, EventArgs e)
        {
            if (txtDNI.Text.Length != 8)
            {
                MessageBox.Show("Tiene que tener mas de 8 dígitos", "Error", MessageBoxButtons.OK);
            }
            else
            {

                foreach (char c in txtDNI.Text)
                {
                    if (!char.IsDigit(c))
                    {
                        MessageBox.Show("No puede haber nada mas que no sea dígitos", "Error", MessageBoxButtons.OK);
                        return;
                    }
                }

                UInt64 n = UInt64.Parse(txtDNI.Text);
                var restoDouble = n % 23;
                int restoInt = (int)restoDouble;
                cbLetra.SelectedIndex = restoInt;

                dni = "" + n + cbLetra.SelectedItem;

            }
        }
    }
}
