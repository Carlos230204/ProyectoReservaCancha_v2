using ReservaCancha.Entidades.Core;

namespace ReservaCancha.LogicaNegocio.Interfaces
{
    public interface IReservaServicio
    {
        Task<IEnumerable<Reserva>> ObtenerTodasAsync();
        Task<Reserva?> ObtenerPorIdAsync(int id);
        Task CrearAsync(Reserva reserva);
        Task ActualizarAsync(Reserva reserva);
        Task CancelarAsync(int idReserva);
        Task<IEnumerable<Reserva>> ObtenerPorRangoAsync(DateTime? fechaInicio, DateTime? fechaFin);
        Task<IEnumerable<Reserva>> ObtenerReservasPagadasAsync();
        Task<IEnumerable<Reserva>> ObtenerReservasGratuitasAsync();
        Task CambiarEstadoAsync(int idReserva, int nuevoEstado);
        Task EliminarAsync(int idReserva);
    }
}