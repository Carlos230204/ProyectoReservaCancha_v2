using ReservaCancha.Entidades.Core;

namespace ReservaCancha.LogicaNegocio.Interfaces
{
    public interface IHistorialReservaServicio
    {
        Task<IEnumerable<HistorialReserva>> ObtenerTodosAsync();
        Task<HistorialReserva?> ObtenerPorIdAsync(int id);
        Task CrearAsync(HistorialReserva historial);
        Task EliminarAsync(int id);
        Task<IEnumerable<HistorialReserva>> ObtenerPorReservaAsync(int idReserva);
    }
}