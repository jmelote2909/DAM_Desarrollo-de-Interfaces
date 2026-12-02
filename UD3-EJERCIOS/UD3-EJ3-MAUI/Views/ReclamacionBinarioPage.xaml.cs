using System.Collections.ObjectModel;

namespace UD3_EJ3_MAUI.Views;

public partial class ReclamacionBinarioPage : ContentPage
{
    public ObservableCollection<Reclamacion> ReclamacionesBinarias { get; set; } = new ObservableCollection<Reclamacion>();

    private string FilePath => Path.Combine(FileSystem.AppDataDirectory, "reclamaciones.bin");

    public ReclamacionBinarioPage()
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

            ReclamacionesBinarias.Add(nueva);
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
        using (FileStream fs = new FileStream(FilePath, FileMode.Create, FileAccess.Write))
        using (BinaryWriter writer = new BinaryWriter(fs))
        {
            writer.Write(ReclamacionesBinarias.Count);
            foreach (Reclamacion r in ReclamacionesBinarias)
            {
                writer.Write(r.Nombre);
                writer.Write(r.Direccion);
                writer.Write(r.Telefono);
                writer.Write(r.EsUrgente);
                writer.Write(r.TipoReclamacion);
                writer.Write(r.Descripcion);
            }
        }
    }

    private async void CargarReclamaciones()
    {
        try
        {
            if (File.Exists(FilePath))
            {
                ReclamacionesBinarias.Clear();
                using (FileStream fs = new FileStream(FilePath, FileMode.Open, FileAccess.Read))
                using (BinaryReader reader = new BinaryReader(fs))
                {
                    int cantidad = reader.ReadInt32();
                    for (int i = 0; i < cantidad; i++)
                    {
                        Reclamacion r = new Reclamacion
                        {
                            Nombre = reader.ReadString(),
                            Direccion = reader.ReadString(),
                            Telefono = reader.ReadString(),
                            EsUrgente = reader.ReadBoolean(),
                            TipoReclamacion = reader.ReadString(),
                            Descripcion = reader.ReadString()
                        };
                        ReclamacionesBinarias.Add(r);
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
