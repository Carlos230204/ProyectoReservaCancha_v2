using ReservaCancha.Entidades.Core;

namespace ReservaCancha.AccesoDatos.Interfaces
{
    public interface IAlumnosDbRepositorio : IRepositorioGenerico<AlumnosDb>
    {
        Task<AlumnosDb?> ObtenerPorCodigoAsync(string codigoAlumno);
    }

    public interface ICanchaRepositorio : IRepositorioGenerico<Cancha>
    {
        Task<IEnumerable<Cancha>> ObtenerDisponiblesAsync();
    }

    public interface IEstadoReservaRepositorio : IRepositorioGenerico<EstadoReserva> { }

    public interface IFacultadRepositorio : IRepositorioGenerico<Facultad> { }

    public interface IHistorialReservaRepositorio : IRepositorioGenerico<HistorialReserva>
    {
        Task<IEnumerable<HistorialReserva>> ObtenerPorUsuarioAsync(int idUsuario);
    }

    public interface IHorarioRepositorio : IRepositorioGenerico<Horario>
    {
        Task<IEnumerable<Horario>> ObtenerDisponiblesPorCanchaAsync(int idCancha);
    }

    public interface INotificacionRepositorio : IRepositorioGenerico<Notificacion>
    {
        Task<IEnumerable<Notificacion>> ObtenerNoEnviadasAsync(int idUsuario);
    }

    public interface IPagoRepositorio : IRepositorioGenerico<Pago>
    {
        Task<IEnumerable<Pago>> ObtenerPagosPendientesAsync();
    }

    public interface IReservaRepositorio : IRepositorioGenerico<Reserva>
    {
        Task<IEnumerable<Reserva>> ObtenerReservasConDetallesAsync();
        Task<IEnumerable<Reserva>> ObtenerActivasPorUsuarioAsync(int idUsuario);
    }

    public interface IRolRepositorio : IRepositorioGenerico<Rol> { }

    public interface IUsuarioRepositorio : IRepositorioGenerico<Usuario>
    {
        Task<Usuario?> ObtenerPorCorreoAsync(string correo);
    }
}
