using CommunityToolkit.Maui.Views;
using historia_interactiva.Servicios;
namespace historia_interactiva.Popups;

public partial class CargarPopup : Popup
{
	public CargarPopup()
	{
		InitializeComponent();
        CanBeDismissedByTappingOutsideOfPopup = false;
    }

    private async void Si_Clicked(object sender, EventArgs e)
    {
        await CloseAsync();
        GuardadoServicio guardado = new GuardadoServicio();

        int escenaGuardada = guardado.CargarEscena();

        await Shell.Current.GoToAsync(
    $"{nameof(LecturaPage)}?escena={escenaGuardada}"
);

    }

    private async void No_Clicked(object sender, EventArgs e)
    {
        await CloseAsync();
    }
}