using Microsoft.AspNetCore.Components;
namespace GestorTareas.Components.Pages
{
    public partial class Alerta : ComponentBase
    {
         // Parametro del mensaje a mostrar
        [Parameter]
        public string Mensaje { get; set; } = "";
        
         // Parametro del tipo: success, warning o danger
         [Parameter]
         public string Tipo { get; set; } = "success";
          // Propiedad que devuelve la clase CSS segun el tipo
          public string ClaseCSS => Tipo switch
          {
              "success" => "alerta-success",
            "warning" => "alerta-warning",
            "danger"  => "alerta-danger",
            // Si no coincide con ninguno usa success por defecto
            _ => "alerta-success"
        };

          
    }
    
}