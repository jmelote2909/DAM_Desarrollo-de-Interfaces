using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EJ_WF
{
    public partial class Form1 : Form
    {

        private List<Pedido> ListaPedidos = new List<Pedido>()
            {
                new Pedido(){ Descripcion = "Placa Base Asus", Fecha = DateTime.Now, CodPedido= 10 },
                new Pedido(){ Descripcion = "Disco Duro SSD", Fecha = DateTime.Now, CodPedido= 20  },
                new Pedido(){ Descripcion = "Tarjeta Gráfica ATI", Fecha = DateTime.Now, CodPedido= 30  }
            };

        public Form1()
        {
            InitializeComponent();
            btnEliminar.Enabled = false;
        }

        private void btnMostrar_Click(object sender, EventArgs e)
        {

            lvPedidos.Items.Clear();

            foreach (Pedido p in ListaPedidos)
            {
                ListViewItem fila = new ListViewItem(p.Descripcion);
                fila.SubItems.Add(p.Fecha.ToString("dd/MM/yyyy"));
                fila.SubItems.Add(p.CodPedido.ToString());

                lvPedidos.Items.Add(fila);
            }

            btnEliminar.Enabled = true;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {

            bool existe = false;

            for (int i = 0; i < ListaPedidos.Count; i++)
            {

                Pedido p = ListaPedidos[i];

                if (p.CodPedido == nudCod.Value)
                {
                    existe = true;
                    ListaPedidos.RemoveAt(i);
                }

            }

            lvPedidos.Items.Clear();

            foreach (Pedido p in ListaPedidos)
            {
                ListViewItem fila = new ListViewItem(p.Descripcion);
                fila.SubItems.Add(p.Fecha.ToString("dd/MM/yyyy"));
                fila.SubItems.Add(p.CodPedido.ToString());

                lvPedidos.Items.Add(fila);
            }

            if (existe)
            {
                MessageBox.Show("Pedido Eliminado.");
                return;
            }
            else
            {
                MessageBox.Show("No existe ese codigo de Pedido.");
                return;
            }

        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            lvPedidos.Items.Clear();
            btnEliminar.Enabled = false;
        }
    }
}
