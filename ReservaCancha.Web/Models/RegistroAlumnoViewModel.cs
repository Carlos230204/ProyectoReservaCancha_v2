namespace ReservaCancha.Web.Models
{
    public class RegistroAlumnoViewModel
    {
        // Paso 1: Código del alumno
        public string CodigoAlumno { get; set; }

        // Datos a mostrar después de validar
        public string Nombre { get; set; }
        public string Apellidos { get; set; }
        public string Correo { get; set; }
        public string Facultad { get; set; }

        // Confirmaciones
        public bool DatosCorrectos { get; set; }
        public bool CrearCuenta { get; set; }

        // Mensaje final
        public string Mensaje { get; set; }
    }

}
