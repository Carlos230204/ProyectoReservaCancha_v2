using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReservaCancha.Entidades.Core
{
    public class Pago
    {
        public int IdPago { get; set; }
        public int? IdReserva { get; set; }
        public string? ComprobantePdf { get; set; }
        public string EstadoPago { get; set; } = "pendiente";
        public decimal? Monto { get; set; }
        public DateOnly? FechaPago { get; set; }

        public Reserva? Reserva { get; set; }
    }
}
