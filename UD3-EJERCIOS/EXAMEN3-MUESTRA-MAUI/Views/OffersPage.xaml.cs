using System.Collections.ObjectModel;

namespace EXAMEN3_MUESTRA_MAUI.Views;

public partial class OffersPage : ContentPage
{
    public ObservableCollection<Offer> Offers { get; set; } = new ObservableCollection<Offer>();

    public OffersPage()
    {
        InitializeComponent();
        LoadOffers();
        BindingContext = this;
    }

    private void LoadOffers()
    {
        Offers.Add(new Offer { Destiny = "Roma", Price = 450, Days = 4, Image = "roma.png" });
        Offers.Add(new Offer { Destiny = "París", Price = 520, Days = 5, Image = "paris.png" });
        Offers.Add(new Offer { Destiny = "Londres", Price = 610, Days = 5, Image = "londres.png" });
        Offers.Add(new Offer { Destiny = "Lisboa", Price = 320, Days = 3, Image = "lisboa.png" });
        Offers.Add(new Offer { Destiny = "Berlín", Price = 580, Days = 6, Image = "berlin.png" });
    }

    private async void collectionOffers_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.Count == 0)
        {
            return;
        }

        Offer? selectedOffer = e.CurrentSelection[0] as Offer;
        if (selectedOffer != null)
        {
            double pricePerDay = (double)selectedOffer.Price / selectedOffer.Days;
            await DisplayAlertAsync("Oferta", $"Destino: {selectedOffer.Destiny}\nPrecio: {selectedOffer.Price} €\nPrecio por día: {pricePerDay:F2} €", "OK");
            collectionOffers.SelectedItem = null;
        }
    }

    private async void btnBack_Clicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}
