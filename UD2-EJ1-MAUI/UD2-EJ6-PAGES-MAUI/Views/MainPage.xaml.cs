namespace UD2_EJ6_PAGES_MAUI
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private async void IBbtTire_Clicked(object sender, EventArgs e)
        {

            //NAVEGAMOS HACIA LA PAGINA DE LOS NEUMATICOS
            await Shell.Current.GoToAsync(nameof(Views.TirePage));

        }

        private async void IBbtDate_Clicked(object sender, EventArgs e)
        {

            //NAVEGAMOS HACIA LA PAGINA DE LAS CITAS
            await Shell.Current.GoToAsync(nameof(Views.DatePage));

        }

        private async void IBbtContact_Clicked(object sender, EventArgs e)
        {

            //NAVEGAMOS HACIA LA PAGINA DE CONTACTO
            await Shell.Current.GoToAsync(nameof(Views.ContactPage));

        }

    }
}
