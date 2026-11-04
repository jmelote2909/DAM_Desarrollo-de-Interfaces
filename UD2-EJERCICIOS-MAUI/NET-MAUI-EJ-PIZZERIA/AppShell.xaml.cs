namespace NET_MAUI_EJ_PIZZERIA
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute("custom-pizza", typeof(Views.CustomPizza));
            Routing.RegisterRoute("confirm-delivery", typeof(Views.ConfirmDeliveryPage));
        }
    }
}
