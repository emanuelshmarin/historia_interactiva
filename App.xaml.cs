using historia_interactiva.Clases;
using historia_interactiva.Servicios;
using Microsoft.Extensions.DependencyInjection;

namespace historia_interactiva
{
    public partial class App : Application
    {
        // La lista estática que usaremos desde cualquier parte
        public static List<Escena> Historia { get; private set; }

        public App()
        {
            InitializeComponent();

            // Siempre sea tema claro
            UserAppTheme = AppTheme.Light;

            // Acá se carga la historia de la manera más simple
            _ = CargarHistoriaAsync(); // "Fire and forget"
        }

        private async Task CargarHistoriaAsync()
        {
            var servicio = new HistoriaServicio();
            Historia = await servicio.CargarHistoriaAsync();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}