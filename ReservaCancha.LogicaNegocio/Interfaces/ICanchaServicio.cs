using ReservaCancha.Entidades.Core;

namespace ReservaCancha.LogicaNegocio.Interfaces
{
    public interface ICanchaServicio
    {
        Task<IEnumerable<Cancha>> ObtenerTodasAsync();
        Task<Cancha?> ObtenerPorIdAsync(int id);
        Task CrearAsync(Cancha cancha);
        Task ActualizarAsync(Cancha cancha);
        Task EliminarAsync(int id);
    }
}
