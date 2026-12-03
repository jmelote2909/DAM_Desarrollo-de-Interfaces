using EXAMEN_MAUI.Models;
using System.ComponentModel;
using System.Collections.ObjectModel;

namespace EXAMEN_MAUI.Views;

public partial class VenderPage : ContentPage
{
    public ObservableCollection<Moto> ListMoto { get; set; } = new ObservableCollection<Moto>{

        new Moto() { NameMoto="Robot", PriceMoto=14, ImageMoto="robot.png", },
        new Moto() { NameMoto="Pelota", PriceMoto=5, ImageMoto="ball.png", },
        new Moto() { NameMoto="Muñeca", PriceMoto=18, ImageMoto="doll.png", },
        new Moto() { NameMoto="Coche carreras", PriceMoto=20, ImageMoto="car.png", }

    };
    //DECLARAMOS EL OBJETO DEL JUGUETE SELECCIONADO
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
	}

    

    private async void btnVolver_Clicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }

    private void btnSeleccionar_Clicked(object sender, EventArgs e)
    {

    }
}