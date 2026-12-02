namespace EJ_MAUI
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        public float precioBase = 0;
        private float precioIngredientes = 0;
        private float precioEntrega = 0;
        private int cantidad = 1;
        private float total = 0;
        private string tamaño = "";
        private String[] ingredientes = new String[4];

        private void ComprueboTamaño()
        {
            tamaño = "";
            if (rbPeq.IsChecked)
            {
                precioBase = 8;
                tamaño = "Pequeña";
            }
            else if (rbMed.IsChecked)
            {
                precioBase = 12;
                tamaño = "Mediana";
            }
            else if (rbGra.IsChecked)
            {
                precioBase = 16;
                tamaño = "Grande";
            }
            ActualizarTotal();
        }

        private void ComprueboIngredientes()
        {

            ingredientes[0] = null;
            ingredientes[1] = null;
            ingredientes[2] = null;
            ingredientes[3] = null;

            precioIngredientes = 0;
            if (chkAceitunas.IsChecked)
            {
                precioIngredientes += (float)1.5;
                ingredientes[0] = "Aceitunas";
            }
            if (chkChampinones.IsChecked)
            {
                precioIngredientes += (float)1.5;
                ingredientes[1] = "Champiñones";
            }
            if (chkJamon.IsChecked)
            {
                precioIngredientes += (float)1.5;
                ingredientes[2] = "Jamón";
            }
            if (chkPiña.IsChecked)
            {
                precioIngredientes += (float)1.5;
                ingredientes[3] = "Piña";
            }
            ActualizarTotal();
        }

        private void ActualizarTotal()
        {
            total = (precioBase + precioIngredientes + precioEntrega) * cantidad;
            lblBase.Text = $"Precio base: € {precioBase}";
            lblIngre.Text = $"Ingredientes: € {precioIngredientes}";
            lblDeliv.Text = $"Delivery: € {precioEntrega}";
            lblCantidad.Text = $"Cantidad: x {cantidad}";
            lblTotal.Text = $"TOTAL: € {total}";

        }

        private void rbPeq_CheckedChanged(object sender, CheckedChangedEventArgs e)
        {
            ComprueboTamaño();
        }

        private void rbMed_CheckedChanged(object sender, CheckedChangedEventArgs e)
        {
            ComprueboTamaño();
        }

        private void rbGra_CheckedChanged(object sender, CheckedChangedEventArgs e)
        {
            ComprueboTamaño();
        }

        private void chkJamon_CheckedChanged(object sender, CheckedChangedEventArgs e)
        {
            ComprueboIngredientes();
        }

        private void chkChampinones_CheckedChanged(object sender, CheckedChangedEventArgs e)
        {
            ComprueboIngredientes();
        }

        private void chkAceitunas_CheckedChanged(object sender, CheckedChangedEventArgs e)
        {
            ComprueboIngredientes();
        }

        private void chkPiña_CheckedChanged(object sender, CheckedChangedEventArgs e)
        {
            ComprueboIngredientes();
        }

        private void sldDomi_Toggled(object sender, ToggledEventArgs e)
        {
            if (sldDomi.IsToggled)
            {
                precioEntrega = 3;
            }
            else
            {
                precioEntrega = 0;
            }
            ActualizarTotal();
        }

        private void sldCantidad_ValueChanged(object sender, ValueChangedEventArgs e)
        {
            cantidad = (int)e.NewValue;
            ActualizarTotal();
        }

        private async void btnConfirmar_Clicked(object sender, EventArgs e)
        {
            string mensajeFinal = $"Tamaño: {tamaño}\nIngredientes: {string.Join(", ", ingredientes.Where(x => x != null))}\nCantidad: {cantidad}\nTotal: € {total}";
            await DisplayAlertAsync("PEDIDO CONFIURMADO", mensajeFinal, "Aceptar");
            return;
        }
    }
}