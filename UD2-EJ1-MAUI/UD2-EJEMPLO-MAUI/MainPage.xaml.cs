namespace UD2_EJEMPLO_MAUI
{
    public partial class MainPage : ContentPage
    {
        
        public MainPage()
        {
            InitializeComponent();
        }

        private async void BtnSend_Clicked(object sender, EventArgs e)
        {
            await DisplayAlertAsync("Entrada", "Has entrado al sistema", "Aceptar");
        }
    }
}
