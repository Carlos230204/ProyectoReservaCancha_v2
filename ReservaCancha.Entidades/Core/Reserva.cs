namespace ReservaCancha.Entidades.Core
{
    public class Reserva
    {
        public int IdReserva { get; set; }
        public int? IdUsuario { get; set; }
        public int? IdEstadoR { get; set; }
        public int? IdHorario { get; set; }
        public DateOnly Fecha { get; set; }
        public TimeOnly HoraInicio { get; set; }
        public TimeOnly HoraFin { get; set; }
        public bool EsCampeonato { get; set; } = false;
        public DateTime CreadoEn { get; set; } = DateTime.UtcNow;
        public bool EsDePago { get; set; } = false;
        public Usuario? Usuario { get; set; }
        public EstadoReserva? EstadoReserva { get; set; }
        public Horario? Horario { get; set; }
        public Pago? Pago { get; set; }
        public ICollection<HistorialReserva> Historial { get; set; } = new List<HistorialReserva>();
        public ICollection<Notificacion> Notificaciones { get; set; } = new List<Notificacion>();
    }
}