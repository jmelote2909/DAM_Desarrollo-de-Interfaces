namespace EXAMEN_MAUI.Views;

public partial class ContactoPage : ContentPage
{
	public ContactoPage()
	{
		InitializeComponent();
	}

    private async void btnEnviar_Clicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(entryCorreo.Text) || string.IsNullOrWhiteSpace(entryNombre.Text) || string.IsNullOrWhiteSpace(editorMensaje.Text))
        {
            await DisplayAlertAsync("Error", "Faltan campos por rellenar", "OK");
        }
        else if (!entryCorreo.Text.Contains('@') || !entryCorreo.Text.Contains('.'))
        {
            await DisplayAlertAsync("Error", "Introduce un correo electrónico válido", "OK");
        }
        else
        {
            await DisplayAlertAsync("Enviado", $"Gracias {entryNombre.Text.Trim()}, hemos recibido tu mensaje. Te contactaremos pronto", "OK");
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