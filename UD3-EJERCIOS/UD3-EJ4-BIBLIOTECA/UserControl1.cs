using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UD3_EJ4_BIBLIOTECA
{
    public partial class UserControl1 : UserControl
    {
        public DateTime DateFirst
        {
            get { return dtpInicio.Value; }
            set { dtpInicio.Value = value; }
        }

        public DateTime DateEnd
        {
            get { return dtpFin.Value; }
            set { dtpFin.Value = value; }
        }

        public UserControl1()
        {
            InitializeComponent();
        }

        private void dtpInicio_ValueChanged(object sender, EventArgs e)
        {
            if (dtpInicio.Value.Date > dtpFin.Value.Date)
            {
                MessageBox.Show("La fecha de inicio no puede ser posterior a la fecha de fin", "Error", MessageBoxButtons.OK);
                dtpInicio.Value = dtpFin.Value;
            }
        }

        private void dtpFin_ValueChanged(object sender, EventArgs e)
        {
            if (dtpFin.Value.Date < dtpInicio.Value.Date)
            {
                MessageBox.Show("La fecha final no puede ser anterior a la fecha de inicio", "Error", MessageBoxButtons.OK);
                dtpFin.Value = dtpInicio.Value;
            }
        }
    }
}
