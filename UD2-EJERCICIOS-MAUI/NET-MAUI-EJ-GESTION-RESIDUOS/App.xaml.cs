using Microsoft.Extensions.DependencyInjection;

namespace NET_MAUI_EJ_GESTION_RESIDUOS
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}