using ReservaCancha.Entidades.Core;

namespace ReservaCancha.LogicaNegocio.Interfaces
{
    public interface IFacultadServicio
    {
        Task<IEnumerable<Facultad>> ObtenerTodasAsync();
        Task<Facultad?> ObtenerPorIdAsync(int id);
        Task CrearAsync(Facultad facultad);
        Task ActualizarAsync(Facultad facultad);
        Task EliminarAsync(int id);
    }
}