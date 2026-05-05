using Microsoft.AspNetCore.Components;
using GestorTareas.Models;

namespace GestorTareas.Components.Pages
{
    public partial class ListaTareas: ComponentBase
    {
        // Tema visual claro u oscuro
        protected string tema = "claro";

        // Lista de tareas inicial
        protected List<TareaModel> tareas = new()
        {
            new TareaModel { Id = 1, Titulo = "Comprar leche" },
            new TareaModel { Id = 2, Titulo = "Estudiar Blazor" },
            new TareaModel { Id = 3, Titulo = "Hacer ejercicio" },
            new TareaModel { Id = 4, Titulo = "Leer un libro" },
            new TareaModel { Id = 5, Titulo = "Cocinar" }
        };

        // Marca la tarea como completada
        protected void Completar(int id)
        {
            var tarea = tareas.FirstOrDefault(t => t.Id == id);
            if (tarea != null)
                tarea.Completada = true;
        }

        // Elimina la tarea de la lista
      // Elimina solo la primera tarea que coincida con el id
protected void Eliminar(int id)
{
    var tarea = tareas.FirstOrDefault(t => t.Id == id);
    if (tarea != null)
        tareas.Remove(tarea);
}
        // Cambia el tema entre claro y oscuro
        protected void CambiarTema()
            => tema = tema == "claro" ? "oscuro" : "claro";
    }
}