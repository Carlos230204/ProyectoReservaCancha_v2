using ReservaCancha.AccesoDatos.Interfaces;
using ReservaCancha.Entidades.Core;
using ReservaCancha.LogicaNegocio.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ReservaCancha.LogicaNegocio.Servicios
{
    public class HistorialReservaServicio : IHistorialReservaServicio
    {
        private readonly IHistorialReservaRepositorio _repositorio;

        public HistorialReservaServicio(IHistorialReservaRepositorio repositorio)
        {
            _repositorio = repositorio;
        }

        public async Task<IEnumerable<HistorialReserva>> ObtenerTodosAsync() =>
            await _repositorio.ObtenerTodosAsync();

        public async Task<HistorialReserva?> ObtenerPorIdAsync(int id) =>
            await _repositorio.ObtenerPorIdAsync(id);

        public async Task CrearAsync(HistorialReserva historial) =>
            await _repositorio.AgregarAsync(historial);

        public async Task EliminarAsync(int id)
        {
            var entidad = await _repositorio.ObtenerPorIdAsync(id);
            if (entidad != null)
                await _repositorio.EliminarAsync(entidad);
        }

        public async Task<IEnumerable<HistorialReserva>> ObtenerPorReservaAsync(int idReserva)
        {
            var lista = await _repositorio.BuscarAsync(h => h.IdReserva == idReserva);
            return lista;
        }
    }
}
