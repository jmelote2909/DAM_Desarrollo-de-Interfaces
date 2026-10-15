using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UD1_EJ4_SAVEDIALOG
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            try
            {
                saveFileDialog1.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";

                if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    string fileName = saveFileDialog1.FileName;

                    //CON LA RUTA VAMOS A CREAR UN FICHERO
                    File.WriteAllLines(fileName, new[]
                    {
                        "Usuario: " + TxtUser.Text,
                        "Contraseña: " + TxtPass.Text
                    });

                    MessageBox.Show("Fichero creado en: " + fileName);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message);
            }
        }

        private void BtnFont_Click(object sender, EventArgs e)
        {
            if (fontDialog1.ShowDialog() == DialogResult.OK)
            {
                TxtUser.Font = fontDialog1.Font;
                TxtPass.Font = fontDialog1.Font;
            }
        }
    }
}
