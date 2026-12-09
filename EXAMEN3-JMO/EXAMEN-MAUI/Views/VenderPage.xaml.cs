using EXAMEN_MAUI.Models;
using System.ComponentModel;
using System.Collections.ObjectModel;

namespace EXAMEN_MAUI.Views;

public partial class VenderPage : ContentPage
{
    public ObservableCollection<Moto> ListMotos { get; set; } = new ObservableCollection<Moto>
    {
        new Moto() { NameMoto = "HONDA CB500F", PriceMoto = 6500, ImageMoto = "honda_cb500f.jpg" },
        new Moto() { NameMoto = "YAMAHA MT-07", PriceMoto = 7800, ImageMoto = "yamaha_mt07.jpg" },
        new Moto() { NameMoto = "KAWASAKI NINJA 400", PriceMoto = 6900, ImageMoto = "kawasaki_ninja400.jpg" },
        new Moto() { NameMoto = "SUZUKI GSX-S750", PriceMoto = 9200, ImageMoto = "suzuki_gsxs750.jpg" },
        new Moto() { NameMoto = "BMW S1000RR", PriceMoto = 21500, ImageMoto = "bmw_s1000rr.jpg" }
    };

    private Moto? _selectedMoto;
    public Moto? SelectedMoto
    {
        get
        {
            return _selectedMoto;
        }
        set
        {
            _selectedMoto = value;
            OnPropertyChanged(nameof(SelectedMoto));
        }
    }

    public VenderPage()
    {
        InitializeComponent();
        BindingContext = this;
        SelectedMoto = ListMotos.FirstOrDefault();
    }

    private async void btnVolver_Clicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }

    private async void btnSeleccionar_Clicked(object sender, EventArgs e)
    {
        if (SelectedMoto == null)
        {
            await DisplayAlertAsync("Error", "No hay ninguna moto seleccionada", "OK");
            return;
        }

        await DisplayAlertAsync("Moto seleccionada", $"Has seleccionado: {SelectedMoto.NameMoto}\nPrecio: {SelectedMoto.PriceMoto:F2} €", "OK");
    }
}