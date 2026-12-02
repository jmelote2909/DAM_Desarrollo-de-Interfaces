using System.Collections.ObjectModel;
using System.Text.Json;

namespace UD3_EJ3_MAUI.Views;

public partial class ReclamacionJSONPage : ContentPage
{
    public ObservableCollection<Reclamacion> Reclamaciones { get; set; } = new ObservableCollection<Reclamacion>();

    private string FilePath => Path.Combine(FileSystem.AppDataDirectory, "reclamaciones.json");

    public ReclamacionJSONPage()
    {
        InitializeComponent();
        BindingContext = this;
        CargarReclamaciones();
    }

    private async void btnGuardar_Clicked(object sender, EventArgs e)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(entryNombre.Text) ||
                string.IsNullOrWhiteSpace(entryDireccion.Text) ||
                string.IsNullOrWhiteSpace(entryTelefono.Text) ||
                pickerTipoReclamacion.SelectedItem == null ||
                string.IsNullOrWhiteSpace(editorDescripcion.Text))
            {
                await DisplayAlertAsync("Error", "Debe rellenar todos los campos", "OK");
                return;
            }

            Reclamacion nueva = new Reclamacion
            {
                Nombre = entryNombre.Text.Trim(),
                Direccion = entryDireccion.Text.Trim(),
                Telefono = entryTelefono.Text.Trim(),
                EsUrgente = checkBoxUrgente.IsChecked,
                TipoReclamacion = pickerTipoReclamacion.SelectedItem.ToString() ?? "",
                Descripcion = editorDescripcion.Text.Trim()
            };

            Reclamaciones.Add(nueva);
            GuardarReclamaciones();
            LimpiarFormulario();

            await DisplayAlertAsync("Éxito", "La reclamación se ha guardado correctamente", "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", ex.Message, "OK");
        }
    }

    private void GuardarReclamaciones()
    {
        string json = JsonSerializer.Serialize(Reclamaciones);
        File.WriteAllText(FilePath, json);
    }

    private async void CargarReclamaciones()
    {
        try
        {
            if (File.Exists(FilePath))
            {
                string json = File.ReadAllText(FilePath);
                var lista = JsonSerializer.Deserialize<List<Reclamacion>>(json);
                if (lista != null)
                {
                    Reclamaciones.Clear();
                    foreach (var r in lista)
                    {
                        Reclamaciones.Add(r);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", ex.Message, "OK");
        }
    }

    private void LimpiarFormulario()
    {
        entryNombre.Text = "";
        entryDireccion.Text = "";
        entryTelefono.Text = "";
        checkBoxUrgente.IsChecked = false;
        pickerTipoReclamacion.SelectedIndex = -1;
        editorDescripcion.Text = "";
    }
}
