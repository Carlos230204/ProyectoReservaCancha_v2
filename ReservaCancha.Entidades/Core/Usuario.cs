using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ReservaCancha.Entidades.Core
{
    public class Usuario
    {
        [Key]
        public int IdUsuario { get; set; }

        [Required(ErrorMessage = "El rol es obligatorio.")]
        public int IdRol { get; set; }

        [StringLength(15)]
        public string? Codigo { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [StringLength(100)]
        public string Nombre { get; set; } = null!;

        [Required(ErrorMessage = "Los apellidos son obligatorios.")]
        [StringLength(150)]
        public string Apellidos { get; set; } = null!;

        [Required(ErrorMessage = "El correo es obligatorio.")]
        [EmailAddress(ErrorMessage = "Formato de correo no válido.")]
        [StringLength(150)]
        public string Correo { get; set; } = null!;

        // Hash almacenado en la base de datos.
        [Column("contrasena_hash")]
        public string? ContrasenaHash { get; set; }

        // Contraseña en texto plano solo usada en formularios
        [NotMapped]
        [DataType(DataType.Password)]
        [Display(Name = "Contraseña")]
        public string? Contrasena { get; set; }

        public bool Activo { get; set; } = true;

        [Display(Name = "Fecha de Registro")]
        public DateTime FechaRegistro { get; set; } = DateTime.UtcNow;

        // Relaciones
        public Rol? Rol { get; set; }
        public ICollection<Reserva> Reservas { get; set; } = new List<Reserva>();
        public ICollection<HistorialReserva> HistorialAcciones { get; set; } = new List<HistorialReserva>();
        public ICollection<Notificacion> Notificaciones { get; set; } = new List<Notificacion>();
    }
}
