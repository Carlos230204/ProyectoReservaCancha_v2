using ReservaCancha.Entidades.Core;

namespace ReservaCancha.LogicaNegocio.Interfaces
{
    public interface IHorarioServicio
    {
        Task<IEnumerable<Horario>> ObtenerTodosAsync();
        Task<Horario?> ObtenerPorIdAsync(int id);
        Task CrearAsync(Horario horario);
        Task ActualizarAsync(Horario horario);
        Task EliminarAsync(int id);
        Task<IEnumerable<Horario>> ObtenerDisponiblesPorFechaAsync(DateOnly fecha);
    }
}