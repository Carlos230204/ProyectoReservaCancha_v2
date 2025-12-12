using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReservaCancha.Entidades.Core
{
    public class Notificacion
    {
        public int IdNotificacion { get; set; }
        public int IdUsuario { get; set; }
        public int? IdReserva { get; set; }
        public string Mensaje { get; set; } = null!;
        public string? Tipo { get; set; }
        public bool Enviado { get; set; } = false;
        public DateTime Fecha { get; set; } = DateTime.UtcNow;

        public Usuario Usuario { get; set; } = null!;
        public Reserva? Reserva { get; set; }
    }
}
