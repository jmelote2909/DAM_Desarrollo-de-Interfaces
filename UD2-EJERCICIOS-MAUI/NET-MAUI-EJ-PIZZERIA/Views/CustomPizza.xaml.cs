using NET_MAUI_EJ_PIZZERIA.Models;

namespace NET_MAUI_EJ_PIZZERIA.Views;

public partial class CustomPizza : ContentPage
{
	public CustomPizza()
	{
		InitializeComponent();
	}

	private async void BackButton_Clicked(object sender, EventArgs e)
	{
		await Shell.Current.GoToAsync("..");
	}

	private async void NextButton_Clicked(object sender, EventArgs e)
	{
		var ingredients = new List<string>();

		if (chkExtraQueso.IsChecked) ingredients.Add("Queso Extra");
		if (chkJamon.IsChecked) ingredients.Add("Jamón");
		if (chkChampinones.IsChecked) ingredients.Add("Champiñones");
		if (chkAceitunas.IsChecked) ingredients.Add("Aceitunas");
		if (chkPimientos.IsChecked) ingredients.Add("Pimientos");

		Pizza.Instance.Ingredients = ingredients;
		await Shell.Current.GoToAsync("confirm-delivery");
	}
}