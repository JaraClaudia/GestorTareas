// Espacio de nombres del proyecto
using Microsoft.AspNetCore.Components;

namespace GestorTareas.Components.Pages
{
// Clase parcial que se conecta con Tarjeta.razor
public partial class Tarjeta: ComponentBase, IDisposable
    {
         // Parámetro que recibe el título desde afuera
         [Parameter]
         public string Titulo{get;set;} = "";

        // Parametro que recibe la descripcion desde afuera
        [Parameter]
         public string Descripcion { get ;set; } = "";
// Parametro que controla cuanto tarda en cargar
        // cada tarjeta tiene su propio tiempo
        [Parameter]
        public int DelayMs { get ;set; } = 1000;

         // Parametro del color del borde
         [Parameter]
         public string Color { get ; set; } ="red";

         // Variable que controla si está cargando
         private bool isLoading = true;

           // Se ejecuta al cargar el componente
          protected override async Task OnInitializedAsync()
        {
             // Usa el delay que le pasamos como parametro
            await Task.Delay(DelayMs);
            // Cuando termina, apaga el loading
            isLoading = false;

        }

    
    // Se ejecuta cuando el componente se destruye
    public void Dispose()
        {
            Console.WriteLine($"Tarjeta'{Titulo}' fue destruida");
        }
    }
}