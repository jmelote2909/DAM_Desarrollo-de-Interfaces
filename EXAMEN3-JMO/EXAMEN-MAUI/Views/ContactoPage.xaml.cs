namespace EXAMEN_MAUI.Views;

public partial class ContactoPage : ContentPage
{
	public ContactoPage()
	{
		InitializeComponent();
	}

    private async void btnEnviar_Clicked(object sender, EventArgs e)
    {
        if (entryCorreo.Text == null || entryNombre.Text == null || editorMensaje.Text == null)
        {
            await DisplayAlertAsync("Error", "Faltan campos por rellenar", "OK");
        }
        else
        {
            await DisplayAlertAsync("Enviado", $"Gracias {entryNombre.Text}, hemos recibido tu mensaje. Te contactaremos prointo", "OK");
            entryCorreo.Text = "";
            entryNombre.Text = "";
            editorMensaje.Text = "";
        }
    }

    private async void btnVolver_Clicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}