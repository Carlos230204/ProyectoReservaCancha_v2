using ReservaCancha.AccesoDatos.Interfaces;
using ReservaCancha.Entidades.Core;
using ReservaCancha.LogicaNegocio.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ReservaCancha.LogicaNegocio.Servicios
{
    public class NotificacionServicio : INotificacionServicio
    {
        private readonly INotificacionRepositorio _repositorio;

        public NotificacionServicio(INotificacionRepositorio repositorio)
        {
            _repositorio = repositorio;
        }

        public async Task<IEnumerable<Notificacion>> ObtenerTodasAsync() =>
            await _repositorio.ObtenerTodosAsync();

        public async Task<Notificacion?> ObtenerPorIdAsync(int id) =>
            await _repositorio.ObtenerPorIdAsync(id);

        public async Task CrearAsync(Notificacion notificacion) =>
            await _repositorio.AgregarAsync(notificacion);

        public async Task MarcarComoEnviadaAsync(int idNotificacion)
        {
            var entidad = await _repositorio.ObtenerPorIdAsync(idNotificacion);
            if (entidad != null)
            {
                entidad.Enviado = true;
                await _repositorio.ActualizarAsync(entidad);
            }
        }

        public async Task<IEnumerable<Notificacion>> ObtenerPendientesPorUsuarioAsync(int idUsuario) =>
            await _repositorio.BuscarAsync(n => n.IdUsuario == idUsuario && !n.Enviado);
    }
}
