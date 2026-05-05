
using Microsoft.AspNetCore.Components;
namespace GestorTareas.Components.Pages
{
    public partial class Registro : ComponentBase
    {
        // Variable para el nombre
        protected string nombre = "";

        // Variable para el email
        protected string email = "";

        // Variable para la contraseña
        protected string contrasena = "";

        // Propiedad que verifica si la contraseña es válida (mínimo 8 caracteres)
        protected bool contrasenaValida => contrasena.Length >= 8;

        // Variable para la fecha de nacimiento
        protected DateTime fechaNacimiento = DateTime.MinValue;

        // Variable para el color seleccionado
        protected string colorSeleccionado = "#000000";

        // Método que limpia todos los campos
        protected void Limpiar()
        {
            nombre = "";
            email = "";
            contrasena = "";
            fechaNacimiento = DateTime.MinValue;
            colorSeleccionado = "#000000";
        }

        // Método que calcula la edad a partir de la fecha de nacimiento
        protected int CalcularEdad(DateTime fecha)
        {
            var hoy = DateTime.Today;
            var edad = hoy.Year - fecha.Year;
            if (fecha.Date > hoy.AddYears(-edad)) edad--;
            return edad;
        }
    }
}
