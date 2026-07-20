using CommunityToolkit.Maui.Views;
using historia_interactiva.Servicios;
namespace historia_interactiva.Popups;

public partial class AlertaPopup : Popup
{
    public bool Respuesta { get; private set; } = false;
    public AlertaPopup()
	{
		InitializeComponent();
        CanBeDismissedByTappingOutsideOfPopup = false;
    }

    private async void Si_Clicked(object sender, EventArgs e)
    {
        Respuesta = true;
        await CloseAsync();
    }

    private async void No_Clicked(object sender, EventArgs e)
    {
        await CloseAsync();
    }
}