namespace APP_CRUD
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();

            //DECLARAMOS LOS EVENTOS CLICKS DE LOS BOTONES
            ButtonsComponent.BtnAnadir.Clicked += BtnAnadir_Clicked;
            ButtonsComponent.BtnModificar.Clicked += BtnModificar_Clicked;
            ButtonsComponent.BtnModificar.Released += BtnModificar_Released;
            ButtonsComponent.BtnEliminar.Focused += BtnEliminar_Focused;
            ButtonsComponent.BtnEliminar.Unfocused += BtnEliminar_Unfocused;
        }

        private void BtnEliminar_Unfocused(object? sender, FocusEventArgs e)
        {
            ImgOvni.IsVisible = true;
        }

        private void BtnEliminar_Focused(object? sender, FocusEventArgs e)
        {
            ImgOvni.IsVisible = false;
        }

        private void BtnModificar_Released(object? sender, EventArgs e)
        {
            ButtonsComponent.BtnModificar.TextColor = Colors.White;
        }

        private void BtnModificar_Clicked(object? sender, EventArgs e)
        {
            ButtonsComponent.BtnModificar.TextColor = Colors.Red;
        }

        private async void BtnAnadir_Clicked(object? sender, EventArgs e)
        {
            await DisplayAlertAsync("Botón Añadir", "Se ha pulsado el botón Añadir", "ok");
        }
    }
}
