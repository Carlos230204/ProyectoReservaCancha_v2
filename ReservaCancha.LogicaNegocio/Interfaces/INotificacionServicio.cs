using ReservaCancha.Entidades.Core;

namespace ReservaCancha.LogicaNegocio.Interfaces
{
    public interface INotificacionServicio
    {
        Task<IEnumerable<Notificacion>> ObtenerTodasAsync();
        Task<Notificacion?> ObtenerPorIdAsync(int id);
        Task CrearAsync(Notificacion notificacion);
        Task MarcarComoEnviadaAsync(int idNotificacion);
        Task<IEnumerable<Notificacion>> ObtenerPendientesPorUsuarioAsync(int idUsuario);
    }
}