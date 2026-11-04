using PRUEBA_EXM_NET_MAUI.Models;
using System.Collections.ObjectModel;

namespace PRUEBA_EXM_NET_MAUI
{
    public partial class MainPage : ContentPage
    {

        ObservableCollection<Tarea> tareas = new ObservableCollection<Tarea>();

        public MainPage()
        {
            InitializeComponent();
            collectionTareas.ItemsSource = tareas;
            ActualizarNumeroDeTareas();
        }

        private async void btnAddTask_Clicked(object? sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(txtDescripcion.Text) || pckAsignatura.SelectedItem is not string asignatura)
            {
                await DisplayAlertAsync("Error", "Por favor, complete todos los campos.", "OK");
                return;
            }
            else
            {

                Tarea nuevaTarea = new Tarea
                {
                    descripcion = txtDescripcion.Text.Trim(),
                    asignatura = asignatura,
                    fecha = DateTime.Parse(dpFecha.Date.ToString()!).ToString("dd/MM/yyyy")
                };

                tareas.Add(nuevaTarea);
                ActualizarNumeroDeTareas();
                txtDescripcion.Text = string.Empty;
                pckAsignatura.SelectedItem = null;
                dpFecha.Date = DateTime.Now;

            }

        }

        private void ActualizarNumeroDeTareas()
        {
            lblTareasPendientes.Text = $"Tareas pendientes: {tareas.Count}";
        }

        private async void collectionTareas_SelectionChanged(object? sender, SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection.FirstOrDefault() is not Tarea tarea)
            {
                return;
            }

            bool tareaTerminada = await DisplayAlertAsync("Tarea terminada", $"¿Has terminado la tarea \"{tarea.descripcion}\"?", "Sí", "No");

            if (tareaTerminada)
            {
                tareas.Remove(tarea);
                ActualizarNumeroDeTareas();
            }

            collectionTareas.SelectedItem = null;
        }
    }
}
