using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UD1_EJ2_QUIZ
{
    public partial class Quiz : Form
    {
        public string CheckMyradiobutton { get; private set; }

        public Quiz()
        {
            InitializeComponent();
        }

        private void Quiz_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void ChkNetWork_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void BtnInform_Click(object sender, EventArgs e)
        {

            //CREAMOS UNA VARIABLE PARA GUARDAR TODA LA INFORMACION DEL USUARIO
            string message_user = "Tu sistema operativo preferido es: ";

            //COMPROBAMOS LOS RADIOS BUTTOMS SI ESTAN SELECCIONADOS
            message_user += CheckMyRadioButton(RbWindows);
            message_user += CheckMyRadioButton(RbLinux);
            message_user += CheckMyRadioButton(RbMac);

            message_user += ", tus especialidades elegidas son ";

            message_user += CheckMyCheckboxbutton(ChkProgram);
            message_user += CheckMyCheckboxbutton(ChkDesign);
            message_user += CheckMyCheckboxbutton(ChkNetWork);

            //METODO PARA QUITAR LA ULTIMA COMA Y PONER UN ESPACIO EN BLANCO
            message_user = message_user.TrimEnd(new char[] { ' ',','});

            message_user += " y el numero total de horas son " + NudHours.Value;

            MessageBox.Show(message_user, "Informe");
        }

        private string CheckMyRadioButton(RadioButton radiobutton)
        {
            if (radiobutton.Checked) return radiobutton.Text;
            return "";
        }
        private string CheckMyCheckboxbutton(CheckBox chkbutton)
        {
            if (chkbutton.Checked) return chkbutton.Text + ", ";
            return "";
        }
    }
}
