using System.Collections.ObjectModel;
using System.ComponentModel;
using UD2_EJ7_CAROUSEL.Models;

namespace UD2_EJ7_CAROUSEL.Views;

public partial class CarouselPage : ContentPage
{
    //VAMOS A DECLARAR UNA COLECCION PARA LOS JUGUETES
    // TIENE YA NOTIFICADO ALGO DE NOTIFICACION DE CAMBIOS, POR ESO USAMOS OBSERVABLE COLLECTION
    public ObservableCollection<Toy> ListToys { get; set; } = new ObservableCollection<Toy>{

		new Toy() { NameToy="Robot", PriceToy=14, ImageToy="robot.png", AgeRecomended=9},
        new Toy() { NameToy="Pelota", PriceToy=5, ImageToy="ball.png", AgeRecomended=4},
        new Toy() { NameToy="Muñeca", PriceToy=18, ImageToy="doll.png", AgeRecomended=6},
        new Toy() { NameToy="Coche carreras", PriceToy=20, ImageToy="car.png", AgeRecomended=5 }

    };

    //DECLARAMOS EL OBJETO DEL JUGUETE SELECCIONADO
    private Toy? _selectedToy;
    public Toy? SelectedToy { 
        get
        {
            return _selectedToy;
        } 
        set
        {
            _selectedToy = value;
            OnPropertyChanged(nameof(SelectedToy));
        }
    }



    public CarouselPage()
	{
		InitializeComponent();

        //CONECTAMOS EL CARROUSEL CON EL OBSERVABLE COLLECTION
        BindingContext = this;
    }
}