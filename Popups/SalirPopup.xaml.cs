using CommunityToolkit.Maui.Views;

namespace historia_interactiva.Popups;

public partial class SalirPopup : CommunityToolkit.Maui.Views.Popup
{
    public SalirPopup()
    {
        InitializeComponent();
        CanBeDismissedByTappingOutsideOfPopup = false;
    }

    private void Si_Clicked(object sender, EventArgs e)
    {
#if ANDROID
        // Cierra la app como si el usuario la deslizara hacia arriba
        Platform.CurrentActivity?.FinishAffinity();
#else
            Application.Current?.Quit();
#endif
    }

    private async void No_Clicked(object sender, EventArgs e)
    {
        await CloseAsync();
    }

}