using CommunityToolkit.Maui.Views;
using CommunityToolkit.Maui.Extensions;
using historia_interactiva.Popups;
using Microsoft.Maui.Graphics.Text;
using historia_interactiva.Servicios;
namespace historia_interactiva.Popups;

public partial class MenuPopup : Popup
{
    public MenuPopup()
    {
        InitializeComponent();
        CanBeDismissedByTappingOutsideOfPopup = false;
    }

    private async void Salir_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.ShowPopupAsync(new SalirPopup());
    }

    private async void Volver_Clicked(object sender, EventArgs e)
    {
        // Cerrar el popup
        await CloseAsync();
        await Shell.Current.GoToAsync("//MainPage");
    }

    private async void Continuar_Clicked(object sender, EventArgs e)
    {

        // Navegar a LecturaPage con esa escena
        await Shell.Current.GoToAsync($"{nameof(LecturaPage)}?escena={LecturaPage.ObtenerEscenaActual()}");

    }
}