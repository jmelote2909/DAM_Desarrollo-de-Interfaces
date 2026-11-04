using NET_MAUI_EJ_GESTION_RESIDUOS.Models;
using System.Collections.ObjectModel;

namespace NET_MAUI_EJ_GESTION_RESIDUOS
{

    public partial class MainPage : ContentPage
    {

        public ObservableCollection<Residuo> OC_Residuos { get; set; } = new ObservableCollection<Residuo>
        {
            new Residuo { name = "Escombro", type = "Obra", quantity = 200 },
            new Residuo { name = "Muebles", type = "Reutilizable", quantity = 17 },
            new Residuo { name = "Aceites", type = "Peligrosos", quantity = 9 },
            new Residuo { name = "Madera", type = "Reciclable", quantity = 30 }
        };

        public MainPage()
        {
            InitializeComponent();
            collectionResiduos.ItemsSource = OC_Residuos;
            ActualizarTotal();
        }

        private void Stepper_ValueChanged(object? sender, ValueChangedEventArgs e)
        {
            lblCantidad.Text = $"{(int)e.NewValue}";
        }

        private async void BtnAgregar_Clicked(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(entryName.Text) || string.IsNullOrWhiteSpace(entryType.Text))
            {
                await DisplayAlertAsync("Falta información", "Introduce un nombre y un tipo de residuo.", "Aceptar");
                return;
            }
            else
            {
                string nombre = entryName.Text.Trim();
                string tipo = entryType.Text.Trim();
                int cantidad = (int)stepperCantidad.Value;

                Residuo? residuoExistente = null;

                foreach (var residuo in OC_Residuos)
                {
                    if (residuo.name.Equals(nombre, StringComparison.OrdinalIgnoreCase) &&
                        residuo.type.Equals(tipo, StringComparison.OrdinalIgnoreCase))
                    {
                        residuoExistente = residuo;
                        break;
                    }
                }

                if (residuoExistente != null)
                {
                    residuoExistente.quantity += cantidad;
                    collectionResiduos.ItemsSource = null;
                    collectionResiduos.ItemsSource = OC_Residuos;
                }
                else
                {
                    OC_Residuos.Add(new Residuo
                    {
                        name = nombre,
                        type = tipo,
                        quantity = cantidad
                    });
                }

                ActualizarTotal();
                entryName.Text = string.Empty;
                entryType.Text = string.Empty;
            }
        }

        private async void BtnEliminar_Clicked(object? sender, EventArgs e)
        {
            if (collectionResiduos.SelectedItem is not Residuo residuo)
            {
                await DisplayAlertAsync("Falta información", "Selecciona un residuo para eliminarlo.", "Aceptar");
                return;
            }

            OC_Residuos.Remove(residuo);
            collectionResiduos.SelectedItem = null;
            ActualizarTotal();
        }

        private void ActualizarTotal()
        {
            var total = 0;

            foreach (var residuo in OC_Residuos)
            {
                total += residuo.quantity;
            }

            lblTotal.Text = $"Total de Residuos: {total}";
        }
    }
}