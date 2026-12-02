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
    public partial class Aceitunas : Form
    {
        public Aceitunas()
        {
            InitializeComponent();
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            // OBTENER LA VARIEDAD DE LA ACEITUNA SELECCIONADA

            if (cbVariedad.SelectedIndex == -1)
            {
                MessageBox.Show("Elige una variedad de aceituna");
                return;
            }

            var rendiminento = 0.0;

            switch (cbVariedad.Text)
            {
                case "Picual":
                    rendiminento = 23.0; 
                    break;
                case "Hojiblanca":
                    rendiminento = 19.0; 
                    break;
                case "Arbequina":
                    rendiminento = 20.0;
                    break;
                case "Manzanilla":
                    rendiminento = 15.0;
                    break;
            }

            // OBTENER EL NUMERO DE KILOS INTRODUCIDO POR EL USUARIO

            var kilos = nudKilos.Value;

            // CALCULAR EL RENDIMIENTO (KILOS * PORCENTAJE)

            var litros = (double) kilos * (rendiminento / 100);

            // MOSTRAR EL RESULTADO
            lbResultado.Text = $"Aceite estimado: {litros} litros ({rendiminento}%)";
        }
    }
}
