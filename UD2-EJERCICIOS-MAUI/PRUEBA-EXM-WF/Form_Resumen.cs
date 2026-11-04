using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PRUEBA_EXM_WF
{
    public partial class Form_Resumen : Form
    {
        public Form_Resumen(List<String> resumen)
        {
            InitializeComponent();
            label1.Text = string.Join("\n", resumen);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }

}