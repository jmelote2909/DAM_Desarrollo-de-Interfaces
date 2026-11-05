namespace NET_MAUI_EJ_APP_BANCO
{
    public partial class MainPage : ContentPage
    {

        List<string> operaciones = new List<string>
        {
            "Compra en supermercado - Cantidad: $50.75 - Fecha: 08/08/2024",
            "Pago de servicios - Cantidad: $100.00 - Fecha: 09/08/2024",
            "Cena en restaurante - Cantidad: $35.50 - Fecha: 10/08/2024",
            "Gasolinera - Cantidad: $60.00 - Fecha: 11/08/2024",
            "Transferencia recibida - Cantidad: $250.00 - Fecha: 12/08/2024",
            "Compra online - Cantidad: $89.99 - Fecha: 13/08/2024",
            "Retirada cajero - Cantidad: $40.00 - Fecha: 14/08/2024",
            "Farmacia - Cantidad: $15.20 - Fecha: 15/08/2024",
            "Suscripción streaming - Cantidad: $12.99 - Fecha: 16/08/2024",
            "Depósito en cuenta - Cantidad: $500.00 - Fecha: 17/08/2024"
        };

        public MainPage()
        {
            InitializeComponent();
            collectionOperaciones.ItemsSource = operaciones;
        }

    }
}
