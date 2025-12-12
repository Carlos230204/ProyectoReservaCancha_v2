using ReservaCancha.Entidades.Core;

namespace ReservaCancha.LogicaNegocio.Interfaces
{
    public interface IRolServicio
    {
        Task<IEnumerable<Rol>> ObtenerTodosAsync();
        Task<Rol?> ObtenerPorIdAsync(int id);
        Task<Rol?> ObtenerPorDescripcionAsync(string descripcion);
        Task CrearAsync(Rol rol);
        Task ActualizarAsync(Rol rol);
        Task EliminarAsync(int id);
    }
}