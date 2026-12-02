using UD3_EJ3_MAUI.Views;

namespace UD3_EJ3_MAUI
{
    public partial class MainPage : ContentPage
    {

        public MainPage()
        {
            InitializeComponent();
        }

        private async void btnCargarBinario_Clicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(ReclamacionBinarioPage));
        }

        private async void btnCargarJSON_Clicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(ReclamacionJSONPage));
        }
    }
}
