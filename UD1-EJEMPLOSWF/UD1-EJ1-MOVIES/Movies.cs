using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UD1_EJ1_MOVIES
{
    public partial class Movies : Form
    {
        public Movies()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void BtnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lblMovie_Click(object sender, EventArgs e)
        {

        }

        private void BtnAddMovie_Click(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(txtMovie.Text))
                {

                    CbMovies.Items.Add(txtMovie.Text);
                    txtMovie.Clear();
                }
                else
                {
                    MessageBox.Show("Pro favor introduce una pelicula", "Advertencia", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Warning);
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}.", "Error del sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CbMovies_SelectedIndexChanged(object sender, EventArgs e)
        {
            LbMovie.Text = CbMovies.Text;
            LbMovie.Visible = true;

        }
    }
}
