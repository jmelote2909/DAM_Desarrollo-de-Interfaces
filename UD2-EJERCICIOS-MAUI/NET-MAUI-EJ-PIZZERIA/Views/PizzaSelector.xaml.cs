using NET_MAUI_EJ_PIZZERIA.Models;

namespace NET_MAUI_EJ_PIZZERIA.Views;

public partial class PizzaSelector : ContentPage
{
	public PizzaSelector()
	{
		InitializeComponent();
	}

	private void Quantity_ValueChanged(object sender, ValueChangedEventArgs e)
	{
		lblQuantity.Text = $"Cantidad: {(int)e.NewValue}";
	}

	private async void NextButton_Clicked(object sender, EventArgs e)
	{
		if (pckPizzaType.SelectedItem is not string pizzaType)
        {
			await DisplayAlertAsync("Falta información", "Selecciona un tipo de pizza.", "Aceptar");
            return;
        }

		Pizza.Instance.Type = pizzaType;
		Pizza.Instance.Quantity = (int)sldQuantity.Value;
		Pizza.Instance.Ingredients.Clear();

		await Shell.Current.GoToAsync("custom-pizza");
    }

}