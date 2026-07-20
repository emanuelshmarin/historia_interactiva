namespace historia_interactiva
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            // Registra la ruta para la nueva página
            Routing.RegisterRoute(nameof(LecturaPage), typeof(LecturaPage));
        }
    }
}
