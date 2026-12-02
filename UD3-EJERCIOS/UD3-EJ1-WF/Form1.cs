using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UD3_EJ1_WF
{
    public partial class Form1 : Form
    {

        public bool cumple { get; set; } = true;
        public bool minuscula{ get; set; } = false;
        public bool mayuscula { get; set; } = false;
        public bool numero { get; set; } = false;
        public bool signo { get; set; } = false;

        public Form1()
        {
            InitializeComponent();
        }

        private void userControl_Leave(object sender, EventArgs e)
        {
            cumple = true;
            minuscula = false;
            mayuscula = false;
            numero = false;
            signo = false;

            if (userControl.Nombre.Length < 5)
            {
                MessageBox.Show("El nombre debe contener mas de 5 caracteres", "Error", MessageBoxButtons.OK);
                cumple = false;
            }
            else if (userControl.Contrasena.Length < 10)
            {
                MessageBox.Show("La contraseña debe contener justo 10 caracteres", "Error", MessageBoxButtons.OK);
                cumple = false;
            }else if (userControl.Nombre.ToLower().Contains("á") || userControl.Nombre.ToLower().Contains("é") || userControl.Nombre.ToLower().Contains("í") || userControl.Nombre.ToLower().Contains("ó") || userControl.Nombre.ToLower().Contains("ú") || userControl.Nombre.ToLower().Contains(".") || userControl.Nombre.ToLower().Contains(",") || userControl.Nombre.ToLower().Contains(";") || userControl.Nombre.ToLower().Contains(":"))
            {
                MessageBox.Show("El nombre no debe contener acentos, ni caracteres especiales", "Error", MessageBoxButtons.OK);
                cumple = false;
            }
            foreach (char c in userControl.Contrasena)
            {
                if (char.IsLower(c))
                {
                    minuscula = true;
                }
                if (char.IsUpper(c))
                {
                    mayuscula = true;
                }
                if (char.IsDigit(c))
                {
                    numero = true;
                }
                if (c.Equals('.') || c.Equals(',') || c.Equals(';') || c.Equals(':'))
                {
                    signo = true;
                }
            }

        }

        private void btnEnviar_Click(object sender, EventArgs e)
        {
            if (cumple && minuscula && mayuscula && numero && signo)
            {
                MessageBox.Show("Nombre: " + userControl.Nombre + "\nContraseña: " + userControl.Contrasena, "Resumen", MessageBoxButtons.OK);
            }
            else
            {
                MessageBox.Show("La contraseña debe contener al menos una letra minúscula, una letra mayúscula, un número y un signo de puntuación", "Error", MessageBoxButtons.OK);
            }
        }
    }
}
