using ReservaCancha.AccesoDatos.Interfaces;
using ReservaCancha.Entidades.Core;
using ReservaCancha.LogicaNegocio.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ReservaCancha.LogicaNegocio.Servicios
{
    public class RolServicio : IRolServicio
    {
        private readonly IRolRepositorio _repositorio;

        public RolServicio(IRolRepositorio repositorio)
        {
            _repositorio = repositorio;
        }
        public async Task<Rol?> ObtenerPorDescripcionAsync(string descripcion)
        {
            return await _repositorio.ObtenerTodosAsync()
                                     .ContinueWith(t => t.Result.FirstOrDefault(r => r.Descripcion == descripcion));
        }
        public async Task<IEnumerable<Rol>> ObtenerTodosAsync() =>
            await _repositorio.ObtenerTodosAsync();

        public async Task<Rol?> ObtenerPorIdAsync(int id) =>
            await _repositorio.ObtenerPorIdAsync(id);

        public async Task CrearAsync(Rol rol) =>
            await _repositorio.AgregarAsync(rol);

        public async Task ActualizarAsync(Rol rol) =>
            await _repositorio.ActualizarAsync(rol);

        public async Task EliminarAsync(int id)
        {
            var entidad = await _repositorio.ObtenerPorIdAsync(id);
            if (entidad != null)
                await _repositorio.EliminarAsync(entidad);
        }
    }
}
