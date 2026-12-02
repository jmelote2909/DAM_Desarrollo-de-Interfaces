namespace EXAMEN3_MUESTRA_MAUI.Views;

public partial class TravelPage : ContentPage
{

    private int[] pricesDestiny = { 300, 350, 400, 250, 320 };

    public TravelPage()
	{
		InitializeComponent();
	}

    private async void btnOffers_Clicked(object sender, EventArgs e)
    {
		await Navigation.PushAsync(new OffersPage());
    }

    private void stepperTravelers_ValueChanged(object sender, ValueChangedEventArgs e)
    {
        lblStepper.Text = e.NewValue.ToString();
    }

    private async void btnCalculate_Clicked(object sender, EventArgs e)
    {
        if (pickerDestiny.SelectedIndex == -1)
        {

            await DisplayAlertAsync("Error", "Elige un destino.", "OK");
            return;

        }

        var priceTravel = pricesDestiny[pickerDestiny.SelectedIndex];
        var numberTravel = (int)stepperTravelers.Value;

        string extras = "";
        if (ChkInsurance.IsChecked)
        {
            priceTravel += 20;
            extras += " Seguro ";
        }

        if (ChkTourist.IsChecked)
        {
            priceTravel += 15;
            extras += " Guía ";
        }

        if (swHotel.IsToggled)
        {
            priceTravel += 100;
            extras += " Hotel ";
        }

        if (extras == "")
        {
            extras = " Ninguno ";
        }

        lblDestiny.Text = $"Destino: ({pickerDestiny.SelectedItem.ToString()})";
        lblTravelers.Text = $"Viajeros: {numberTravel} ({priceTravel} € por persona)";
        lblExtras.Text = $"Extras: {extras}";
        lblTotal.Text = $"TOTAL: {priceTravel * numberTravel} €";
        panelCost.IsVisible = true;
    }

    private void btnClose_Clicked(object sender, EventArgs e)
    {
        panelCost.IsVisible = false;
    }
}