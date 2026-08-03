using historia_interactiva.Popups;
using Microsoft.Maui.Graphics.Text;
using CommunityToolkit.Maui.Views;
using CommunityToolkit.Maui.Extensions;
namespace historia_interactiva.Popups;

public partial class ContactoPopup : Popup
{
	public ContactoPopup()
	{
		InitializeComponent();
	}

    private async void WhatsApp_Clicked(object sender, EventArgs e)
    {
        await Launcher.Default.OpenAsync("https://wa.me/5492262306262");
    }

    private async void Ig_Clicked(object sender, EventArgs e)
    {
        await Launcher.Default.OpenAsync("https://www.instagram.com/lechuzagames/");
    }

    private async void Mail_Clicked(object sender, EventArgs e)
    {
        await Launcher.Default.OpenAsync("mailto:emanuelshmarin@gmail.com");
    }

    private async void Volver_Clicked(object sender, EventArgs e)
    {
        await CloseAsync();
    }
}