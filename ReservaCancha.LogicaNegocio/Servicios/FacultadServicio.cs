using ReservaCancha.AccesoDatos.Interfaces;
using ReservaCancha.Entidades.Core;
using ReservaCancha.LogicaNegocio.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ReservaCancha.LogicaNegocio.Servicios
{
    public class FacultadServicio : IFacultadServicio
    {
        private readonly IFacultadRepositorio _repositorio;

        public FacultadServicio(IFacultadRepositorio repositorio)
        {
            _repositorio = repositorio;
        }

        public async Task<IEnumerable<Facultad>> ObtenerTodasAsync() =>
            await _repositorio.ObtenerTodosAsync();

        public async Task<Facultad?> ObtenerPorIdAsync(int id) =>
            await _repositorio.ObtenerPorIdAsync(id);

        public async Task CrearAsync(Facultad facultad) =>
            await _repositorio.AgregarAsync(facultad);

        public async Task ActualizarAsync(Facultad facultad) =>
            await _repositorio.ActualizarAsync(facultad);

        public async Task EliminarAsync(int id)
        {
            var entidad = await _repositorio.ObtenerPorIdAsync(id);
            if (entidad != null)
                await _repositorio.EliminarAsync(entidad);
        }
    }
}
