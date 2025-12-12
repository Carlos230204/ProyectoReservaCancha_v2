using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReservaCancha.Entidades.Core
{
    public class Horario
    {
        public int IdHorario { get; set; }
        public int IdCancha { get; set; }
        public DateOnly Fecha { get; set; }
        public TimeOnly HoraInicio { get; set; }
        public TimeOnly HoraFin { get; set; }
        public bool Disponible { get; set; } = true;

        public Cancha Cancha { get; set; } = null!;
        public Reserva? Reserva { get; set; }
    }
}
