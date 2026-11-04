using NET_MAUI_EJ_PIZZERIA.Models;

namespace NET_MAUI_EJ_PIZZERIA.Views;

public partial class ConfirmDeliveryPage : ContentPage
{
	public ConfirmDeliveryPage()
	{
		InitializeComponent();
	}

	private async void BackButton_Clicked(object sender, EventArgs e)
	{
		await Shell.Current.GoToAsync("..");
	}

	private async void ConfirmButton_Clicked(object sender, EventArgs e)
	{
		var ingredients = Pizza.Instance.Ingredients.Count == 0
			? "Ninguno"
			: string.Join(", ", Pizza.Instance.Ingredients);

		var message = $"Pizza: {Pizza.Instance.Type}\n" +
			$"Cantidad: {Pizza.Instance.Quantity}\n" +
			$"Ingredientes: {ingredients}\n" +
			$"Entrega: {datePicker.Date:dd/MM/yyyy}";

		await DisplayAlertAsync("Pedido confirmado", message, "Aceptar");
		await Shell.Current.GoToAsync("//MainPage");
	}
}