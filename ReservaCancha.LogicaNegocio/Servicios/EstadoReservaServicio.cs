using ReservaCancha.AccesoDatos.Interfaces;
using ReservaCancha.Entidades.Core;
using ReservaCancha.LogicaNegocio.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ReservaCancha.LogicaNegocio.Servicios
{
    public class EstadoReservaServicio : IEstadoReservaServicio
    {
        private readonly IEstadoReservaRepositorio _repositorio;

        public EstadoReservaServicio(IEstadoReservaRepositorio repositorio)
        {
            _repositorio = repositorio;
        }

        public async Task<IEnumerable<EstadoReserva>> ObtenerTodosAsync() =>
            await _repositorio.ObtenerTodosAsync();

        public async Task<EstadoReserva?> ObtenerPorIdAsync(int id) =>
            await _repositorio.ObtenerPorIdAsync(id);

        public async Task CrearAsync(EstadoReserva estado) =>
            await _repositorio.AgregarAsync(estado);

        public async Task ActualizarAsync(EstadoReserva estado) =>
            await _repositorio.ActualizarAsync(estado);

        public async Task EliminarAsync(int id)
        {
            var entidad = await _repositorio.ObtenerPorIdAsync(id);
            if (entidad != null)
                await _repositorio.EliminarAsync(entidad);
        }
    }
}
