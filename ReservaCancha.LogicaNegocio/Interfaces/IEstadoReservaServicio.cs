using ReservaCancha.Entidades.Core;

namespace ReservaCancha.LogicaNegocio.Interfaces
{
    public interface IEstadoReservaServicio
    {
        Task<IEnumerable<EstadoReserva>> ObtenerTodosAsync();
        Task<EstadoReserva?> ObtenerPorIdAsync(int id);
        Task CrearAsync(EstadoReserva estado);
        Task ActualizarAsync(EstadoReserva estado);
        Task EliminarAsync(int id);
    }
}