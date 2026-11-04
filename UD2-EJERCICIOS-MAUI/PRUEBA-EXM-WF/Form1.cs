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
    public partial class Form1 : Form
    {

        private const decimal PRECIO_5K = 8;
        private const decimal PRECIO_10K = 12;
        private const decimal PRECIO_MEDIA = 18;
        private const decimal SOCIO = 3;

        public Form1()
        {
            InitializeComponent();
        }

        private decimal calcularPrecio()
        {
            decimal precio = 0;
            if (rb5km.Checked)
            {
                precio = PRECIO_5K;
            }
            else if (rb10km.Checked)
            {
                precio = PRECIO_10K;
            }
            else if (rbMedia.Checked)
            {
                precio = PRECIO_MEDIA;
            }
            if (chkSocio.Checked)
            {
                precio -= SOCIO;
            }
            return precio;
        }

        private bool validarDatos()
        {
            if (txtNombre.Text == "")
            {
                MessageBox.Show("Debe ingresar un nombre", "ERROR!!");
                return false;
            }
            if (cbTalla.SelectedIndex == -1)
            {
                MessageBox.Show("Debe seleccionar una talla", "ERROR!!");
                return false;
            }
            return true;
        }

        private string obtenerDistancia()
        {
            if (rb5km.Checked)
            {
                return "5KM";
            }
            else if (rb10km.Checked)
            {
                return "10KM";
            }
            else if (rbMedia.Checked)
            {
                return "MEDIA MARATON";
            }
            return "";
        }


        private List<String> obtenerResumen()
        {
            
            return new List<String>
            {

                "Corredor: " + txtNombre.Text.Trim(),
                "Edad: " + nupEdad.Value.ToString(),
                "Distancia: " + obtenerDistancia(),
                "Talla: " + cbTalla.SelectedItem.ToString(),
                "Socio: " + (chkSocio.Checked ? "Sí" : "No"),
                "Precio: " + calcularPrecio()

            };
        }

        private void btnResumen_Click(object sender, EventArgs e)
        {

            if (!validarDatos()) return;

            //MessageBox.Show(string.Join("\n", obtenerResumen()), "RESUMEN DE LA CARRERA");ç

            using (Form resumen = new Form_Resumen(obtenerResumen()))
            {
                resumen.ShowDialog();
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {

            if (!validarDatos()) return;

        }
    }
}
