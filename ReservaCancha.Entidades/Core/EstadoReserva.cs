using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReservaCancha.Entidades.Core
{
    public class EstadoReserva
    {
        public int IdEstadoR { get; set; }
        public string NombreEstado { get; set; } = null!;

        public ICollection<Reserva> Reservas { get; set; } = new List<Reserva>();
    }
}