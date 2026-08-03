using CommunityToolkit.Maui.Extensions;
using historia_interactiva.Popups;
using historia_interactiva.Servicios;
using System.Reflection.Metadata.Ecma335;

namespace historia_interactiva
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private async void leerHistoria(object sender, EventArgs e)
        {
            GuardadoServicio guardado = new GuardadoServicio();

            int escenaGuardada = guardado.CargarEscena();

            if (escenaGuardada == 0)
            {
                await Shell.Current.GoToAsync(
                $"{nameof(LecturaPage)}?escena={0}");
            }
            else
            {
                var popup = new AlertaPopup();

                await this.ShowPopupAsync(popup);

                if (popup.Respuesta == true)
                {
                    await Shell.Current.GoToAsync(
                $"{nameof(LecturaPage)}?escena={0}");
                }
            } 
        }

        private async void cargarPartida(object sender, EventArgs e)
        {
            var popup = new CargarPopup();

            await this.ShowPopupAsync(popup);
        }

        private async void salirDeLaApp(object sender, EventArgs e)
        {
            var popup = new SalirPopup();

            await this.ShowPopupAsync(popup);
        }

        private async void contactar(object sender, EventArgs e)
        {
            var popup = new ContactoPopup();

            await this.ShowPopupAsync(popup);
        }
    }
}
