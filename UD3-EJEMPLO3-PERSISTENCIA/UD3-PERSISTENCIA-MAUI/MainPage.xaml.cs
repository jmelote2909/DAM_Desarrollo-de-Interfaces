namespace UD3_PERSISTENCIA_MAUI
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
            LoadDataClient();
        }

        private async void LoadDataClient()
        {
            try
            {
                // CARGAR LAS VARIABLES DE CONFIGURACION
                entryClient.Text = Preferences.Get("NameClient", "");
                entryEmail.Text = Preferences.Get("EmailClient", "");

                // PARA EL PRESUPUESTO. PASAMOS DE DOUBLE A STRING
                var budget = Preferences.Get("BudgetClient", 0.0);
                entryBudget.Text = budget.ToString();

                // PARA LA LISTA DESPLEGABLE, VAMOS A COMVERTIR EL VALOR DE CONFIGURACION EN UN INDICE COMPATIBLE CON EL PICKER
                var destiny = Preferences.Get("destiny", "");
                if (!string.IsNullOrEmpty(destiny))
                {
                    var list = pickerDestiny.ItemsSource.Cast<string>().ToList();

                    // BUsCAR EL ELEMENTO Que HAY DENTRO DE LA VAriaBLE DE CONFIGURACION
                    var index = list.IndexOf(destiny);

                    if (index > 0)
                    {
                        pickerDestiny.SelectedIndex = index;
                    }
                }
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync("Error Load", ex.Message, "OK");
            }
        }

        private async void btnSave_Clicked(object sender, EventArgs e)
        {
            try
            {
                // GUARDAR INFORMACION EN LA CONFIGURACION DE LA APP
                Preferences.Set("NameClient", entryClient.Text ?? "");
                Preferences.Set("EmailClient", entryEmail.Text ?? "");
                Preferences.Set("destiny", pickerDestiny.SelectedItem.ToString());

                // TENEMOS QUE PARSEAR EL STRING DEL PRESUPUESTO A UN DOUBLE
                if (double.TryParse(entryBudget.Text, out double resultBudget))
                {
                    Preferences.Set("BudgetClient", resultBudget);
                }

                // GUARDAMOS Y BORRAMOS LOS DATOS DEL FORMULARIO
                CleanForm();
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync("Error Save", ex.Message, "OK");

            }
        }

        private async void btnLoad_Clicked(object sender, EventArgs e)
        {
            LoadDataClient();
        }

        private async void btnDelete_Clicked(object sender, EventArgs e)
        {
            try
            {

                bool confirm = await DisplayAlertAsync("Confirmación", "¿Borrar todos los datos?", "SI", "NO");

                if (confirm)
                {
                    // GUARDAMOS Y BORRAMOS LOS DATOS DEL FORMULARIO
                    CleanForm();
                }
            
                
            }
            catch(Exception ex)
            {
                await DisplayAlertAsync("Error", ex.Message, "OK");
            }
        }

        private void CleanForm()
        {
            entryClient.Text = "";
            entryEmail.Text = "";
            entryBudget.Text = "";
            pickerDestiny.SelectedIndex = -1;
            entryBudget.Text = "";
        }

    }
}
