using CommunityToolkit.Maui;
using CommunityToolkit.Maui.Extensions;
using historia_interactiva.Clases;
using historia_interactiva.Popups;
using historia_interactiva.Servicios;
using Microsoft.Maui.Graphics.Text;
using static System.Net.Mime.MediaTypeNames;
namespace historia_interactiva;

[QueryProperty(nameof(Escena), "escena")]
public partial class LecturaPage : ContentPage
{
    List<Escena> HistoriaCompleta = App.Historia;

    GuardadoServicio guardado = new GuardadoServicio();

    bool primeraEjecucion = true;

    public int EscenaActualId;

    string nombre_personaje;

    // Esta sirve para volver a la misma pagina, es problema del menu - continuar
    private static int _escenaActualId;
    public int Escena
    {
        set
        {
            EscenaActualId = value;
            _escenaActualId = value;
            CambiarEscena(EscenaActualId);
        }
    }

    public LecturaPage()
    {
        InitializeComponent();
    }

    public LecturaPage(int escenaGuardada)
    {
        InitializeComponent();

        EscenaActualId = escenaGuardada;

        CambiarEscena(EscenaActualId);
    }

    public async Task CambiarEscena(int opcion)
    {
        if (primeraEjecucion)
        {
            primeraEjecucion = false;
            await Task.Delay(250); // le da tiempo a que la página termine de renderizarse
        }
        // Cargo los datos de la escena en variables mas descriptivas
        TipoEscena tipoEscena = HistoriaCompleta[opcion].Tipo;

        string imagen = $"id{HistoriaCompleta[opcion].Id}.png";

        string personaje = HistoriaCompleta[opcion].Personaje;

        string textoNarrativo = HistoriaCompleta[opcion].Texto;

        List<Opcion> opciones = HistoriaCompleta[opcion].Opciones;

        // Agrego informacion en común y borro los botones

        ImagenIlustrativa.Source = imagen;

        OpcionesContainer.Clear();

        if (tipoEscena == TipoEscena.Narracion)
        {
            narracion.Text = textoNarrativo;
        }
        // Si es un diálogo, se agrega el texto letra por letra
        else
        {
            narracion.Text = "";

            for (int i = 0; i < textoNarrativo.Count(); i++)
            {
                narracion.Text += textoNarrativo[i]; // Agrega una letra
                await Task.Delay(20);         // Espera "velocidadMs" milisegundos
            }

        }
        // Crear botones para cada opción de la escena actual
        foreach (Opcion boton in opciones)
        {
            Button miBoton = new Button();
            miBoton.LineBreakMode = LineBreakMode.WordWrap;
            miBoton.MinimumHeightRequest = 60;
            miBoton.VerticalOptions = LayoutOptions.Start;
            miBoton.TextColor = Colors.White;
            miBoton.FontSize = 17;
            miBoton.FontFamily = "Merriweather";
            miBoton.CornerRadius = 18;
            miBoton.Padding = new Thickness(10);
            miBoton.Margin = new Thickness(0, 4);
            miBoton.HorizontalOptions = LayoutOptions.Fill;


            if (tipoEscena == TipoEscena.Narracion)
            {
                miBoton.Text = boton.Texto;
            }

            // Se le agrega un "-" al texto del botón si es una escena de diálogo
            else
            { miBoton.Text = $"—{boton.Texto}"; }

            miBoton.Clicked += (sender, e) =>
            {
                EscenaActualId = boton.IdDestino;
                _escenaActualId = boton.IdDestino;
                guardado.GuardarEscena(EscenaActualId);
                CambiarEscena(EscenaActualId);
            };

            OpcionesContainer.Add(miBoton);
        }

        await ScroLectura.ScrollToAsync(0, 0, false);
         
        // Animar el nombre
        if (nombre_personaje == personaje)
        {
            nombrePersonaje.Text = personaje;
        }
        else
        {
            nombrePersonaje.Text = new string(' ', personaje.Length);

            for (int i = 0; i < personaje.Length; i++)
            {
                nombrePersonaje.Text = nombrePersonaje.Text.Remove(personaje.Length - 1);
                nombrePersonaje.Text = nombrePersonaje.Text.Insert(i, personaje[i].ToString());
                await Task.Delay(180);
            }
        }

        nombre_personaje = personaje;

    }

    private async void Menu_Clicked(object sender, EventArgs e)
    {
        guardado.GuardarEscena(EscenaActualId);

        var popup = new MenuPopup();

        await this.ShowPopupAsync(popup);
    }

    public static int ObtenerEscenaActual()  // ES static
    {
        return _escenaActualId;
    }
}