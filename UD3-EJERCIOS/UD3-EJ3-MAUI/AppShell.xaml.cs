using UD3_EJ3_MAUI.Views;

namespace UD3_EJ3_MAUI
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(ReclamacionJSONPage), typeof(ReclamacionJSONPage));
            Routing.RegisterRoute(nameof(ReclamacionBinarioPage), typeof(ReclamacionBinarioPage));
        }
    }
}
