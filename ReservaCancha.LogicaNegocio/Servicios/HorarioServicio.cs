using ReservaCancha.AccesoDatos.Interfaces;
using ReservaCancha.Entidades.Core;
using ReservaCancha.LogicaNegocio.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ReservaCancha.LogicaNegocio.Servicios
{
    public class HorarioServicio : IHorarioServicio
    {
        private readonly IHorarioRepositorio _repositorio;

        public HorarioServicio(IHorarioRepositorio repositorio)
        {
            _repositorio = repositorio;
        }

        public async Task<IEnumerable<Horario>> ObtenerTodosAsync() =>
            await _repositorio.ObtenerTodosAsync();

        public async Task<Horario?> ObtenerPorIdAsync(int id) =>
            await _repositorio.ObtenerPorIdAsync(id);

        public async Task CrearAsync(Horario horario) =>
            await _repositorio.AgregarAsync(horario);

        public async Task ActualizarAsync(Horario horario) =>
            await _repositorio.ActualizarAsync(horario);

        public async Task EliminarAsync(int id)
        {
            var entidad = await _repositorio.ObtenerPorIdAsync(id);
            if (entidad != null)
                await _repositorio.EliminarAsync(entidad);
        }

        public async Task<IEnumerable<Horario>> ObtenerDisponiblesPorFechaAsync(DateOnly fecha)
        {
            var lista = await _repositorio.BuscarAsync(h => h.Fecha == fecha && h.Disponible);
            return lista;
        }
    }
}
