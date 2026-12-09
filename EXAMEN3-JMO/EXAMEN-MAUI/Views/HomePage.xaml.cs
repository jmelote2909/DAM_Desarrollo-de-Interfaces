namespace EXAMEN_MAUI.Views;

public partial class HomePage : ContentPage
{
    private string tipo = "";
	public HomePage()
	{
		InitializeComponent();
	}

    private async void btnMostrar_Clicked(object sender, EventArgs e)
    {
        
        if (pickerMarca.SelectedIndex == -1 || pickerProvincia.SelectedIndex == -1 || (!rbG.IsChecked && !rbH.IsChecked && !rbE.IsChecked))
        {
            await DisplayAlertAsync("Error", "Faltan campos por rellenar", "OK");

        }
        else
        {
            lblModeloRes.Text = "Modelo: " + pickerMarca.SelectedItem.ToString();
            lblProvinciaRes.Text = "Provincia: " + pickerProvincia.SelectedItem.ToString();

            if (rbG.IsChecked)
            {
                tipo = "Gasolina";
            }
            else if (rbH.IsChecked)
            {
                tipo = "Hibrida";
            }
            else if (rbE.IsChecked)
            {
                tipo = "Electrica";
            }

            lblTipoRes.Text = "Tipo de motor: " + tipo;

            borderDatos.IsVisible = true;
        }

    }

    private void btnCerrar_Clicked(object sender, EventArgs e)
    {
        borderDatos.IsVisible = false;
    }

    private async void btnContacto_Clicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ContactoPage());
    }

    private async void btnVender_Clicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new VenderPage());
    }
}