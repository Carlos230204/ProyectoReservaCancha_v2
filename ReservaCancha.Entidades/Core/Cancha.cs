using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ReservaCancha.Entidades.Core
{
    public class Cancha
    {
        public int IdCancha { get; set; }

        [Required(ErrorMessage = "El nombre de la cancha es obligatorio.")]
        [StringLength(100, ErrorMessage = "El nombre no puede tener más de 100 caracteres.")]
        public string Nombre { get; set; } = null!;

        [Required(ErrorMessage = "La ubicación es obligatoria.")]
        [StringLength(150, ErrorMessage = "La ubicación no puede tener más de 150 caracteres.")]
        public string Ubicacion { get; set; } = null!;

        [Required(ErrorMessage = "La capacidad es obligatoria.")]
        [Range(1, 20, ErrorMessage = "La capacidad debe estar entre 1 y 20 personas.")]
        public int Capacidad { get; set; }

        [Required(ErrorMessage = "Debe ingresar el tipo de superficie.")]
        [StringLength(50, ErrorMessage = "El tipo de superficie no puede tener más de 50 caracteres.")]
        public string TipoSuperficie { get; set; } = null!;

        [Required(ErrorMessage = "Debe seleccionar el estado de la cancha.")]
        public string Estado { get; set; } = null!;

        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;

        public ICollection<Horario> Horarios { get; set; } = new List<Horario>();
    }
}
