using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UD1_EJERCICIOWF_03
{
    public partial class ActividadesForm : Form
    {
        private List<Actividad> ListaActividades;

        public ActividadesForm()
        {
            InitializeComponent();
        }

        private void ActividadesForm_Load(object sender, EventArgs e)
        {
            //VAMOS A INICIALIZAR LA LISTA DE ACTIVIDADES
            ListaActividades = new List<Actividad>()
            {

                new Actividad() { CodigoActividad = "A001", NombreActividad = "Yoga", SalaActividad = "Sala 1", DescripcionActividad = 1 },
                new Actividad() { CodigoActividad = "A002", NombreActividad = "Pilates", SalaActividad = "Sala 2", DescripcionActividad = 2 },
                new Actividad() { CodigoActividad = "A003", NombreActividad = "Zumba", SalaActividad = "Sala 3", DescripcionActividad = 3 },
                new Actividad() { CodigoActividad = "A004", NombreActividad = "Spinning", SalaActividad = "Sala 4", DescripcionActividad = 4 }

            };

            foreach (Actividad actividad in ListaActividades)
            {
                ListViewItem fila = new ListViewItem(actividad.CodigoActividad);
                fila.SubItems.Add(actividad.NombreActividad);
                fila.SubItems.Add(actividad.SalaActividad);
                fila.SubItems.Add(actividad.DescripcionActividad.ToString());

                LvActis.Items.Add(fila);
            }
        }
    }
}
