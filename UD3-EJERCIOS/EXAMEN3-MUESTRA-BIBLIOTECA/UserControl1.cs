using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EXAMEN3_MUESTRA_BIBLIOTECA
{
    public partial class UserControl1 : UserControl
    {
        public string Resultado { get; set; } = "";

        public UserControl1()
        {
            InitializeComponent();
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtPeso.Text, out int peso) || !int.TryParse(txtAltura.Text, out int altura))
            {
                MessageBox.Show("El peso y la altura deben ser números enteros", "Error", MessageBoxButtons.OK);
                Reiniciar();
                return;
            }

            if (peso < 20 || peso > 300 || altura < 100 || altura > 250)
            {
                MessageBox.Show("El peso debe estar entre 20 y 300 kg y la altura entre 100 y 250 cm", "Error", MessageBoxButtons.OK);
                Reiniciar();
                return;
            }

            double alturaMetros = altura / 100.0;
            double imc = peso / (alturaMetros * alturaMetros);
            string categoria = "";

            if (imc < 18.5)
            {
                categoria = "Bajo peso";
                lstCategorias.SelectedIndex = 0;
                lblResultado.BackColor = Color.Yellow;
            }
            else if (imc < 25)
            {
                categoria = "Normal";
                lstCategorias.SelectedIndex = 1;
                lblResultado.BackColor = Color.LightGreen;
            }
            else if (imc < 30)
            {
                categoria = "Sobrepeso";
                lstCategorias.SelectedIndex = 2;
                lblResultado.BackColor = Color.Yellow;
            }
            else
            {
                categoria = "Obesidad";
                lstCategorias.SelectedIndex = 3;
                lblResultado.BackColor = Color.Red;
            }

            lblResultado.Text = "IMC: " + imc.ToString("F2");
            Resultado = "IMC " + imc.ToString("F2") + " - " + categoria;
        }

        private void Reiniciar()
        {
            txtPeso.Text = "";
            txtAltura.Text = "";
            lblResultado.Text = "IMC: --";
            lblResultado.BackColor = SystemColors.Control;
            lstCategorias.SelectedIndex = -1;
            Resultado = "";
        }
    }
}
