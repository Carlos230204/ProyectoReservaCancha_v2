using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReservaCancha.Entidades.Core
{
    public class HistorialReserva
    {
        public int IdHistorial { get; set; }
        public int? IdReserva { get; set; }
        public int? IdUsuario { get; set; }
        public string Accion { get; set; } = null!;
        public string? Detalle { get; set; }
        public DateTime Fecha { get; set; } = DateTime.UtcNow;

        public Reserva? Reserva { get; set; }
        public Usuario? Usuario { get; set; }
    }
}