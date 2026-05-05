using Microsoft.AspNetCore.Components;
using GestorTareas.Models;
namespace GestorTareas.Components.Pages
{
    public partial class TareaItem : ComponentBase
    {
        // Parámetro que recibe la tareadesde el padre
        [Parameter]
        public TareaModel Tarea { get; set; } = default!;
        // Evento que avisa al padre cuando se completa la tarea
        [Parameter]
        public EventCallback<int> OnCompletar { get; set; }
        // Evento que avisa al madre cuando se elimina la tarea
        [Parameter]
        public EventCallback<int> OnEliminar { get; set; }  
        // recibe el tema visual desde cascadingValue
        [CascadingParameter]    
        public string Tema { get; set; } = "claro";
        // Método que se llama al hacer clic en el botón de completar
        protected async Task CompletarClick()

         => await OnCompletar.InvokeAsync(Tarea.Id);

           // Metodo que invoca el evento OnEliminar

   
        protected async Task EliminarClick()
        {
            await OnEliminar.InvokeAsync(Tarea.Id);
        }   

    }    
}