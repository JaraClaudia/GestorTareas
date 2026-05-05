namespace GestorTareas.Models
{
    //modelo que representa una tarea
    public class TareaModel
    {
        // identificardor unico de la tarea
        public int Id{ get; set; }
        // titulo de la tarea     
           public string Titulo { get; set; } = "";
        // Indica si la tarea esta completada o no
        public bool Completada { get; set; } = false;
        

    }
}