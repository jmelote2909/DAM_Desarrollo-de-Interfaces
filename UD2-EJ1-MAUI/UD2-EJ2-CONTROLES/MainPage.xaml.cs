namespace UD2_EJ2_CONTROLES
{
    public partial class MainPage : ContentPage
    {


        public MainPage()
        {
            InitializeComponent();
        }

        private async Task ImageButton_Clicked(object sender, EventArgs e)
        {
            await DisplayAlertAsync("Botón con imagen", "Imagen pulsada", "Aceptar");
        }

        private void Slider_ValueChanged(object sender, ValueChangedEventArgs e)
        {

        }
    }
}
