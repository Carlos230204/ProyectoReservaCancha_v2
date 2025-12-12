using ReservaCancha.AccesoDatos.Interfaces;
using ReservaCancha.Entidades.Core;
using ReservaCancha.LogicaNegocio.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ReservaCancha.LogicaNegocio.Servicios
{
    public class CanchaServicio : ICanchaServicio
    {
        private readonly ICanchaRepositorio _repositorio;

        public CanchaServicio(ICanchaRepositorio repositorio)
        {
            _repositorio = repositorio;
        }

        public async Task<IEnumerable<Cancha>> ObtenerTodasAsync()
        {
            var canchas = await _repositorio.ObtenerTodosAsync();
            return canchas.OrderBy(c => c.IdCancha);
        }

        public async Task<Cancha?> ObtenerPorIdAsync(int id) =>
            await _repositorio.ObtenerPorIdAsync(id);

        public async Task CrearAsync(Cancha cancha)
        {
            cancha.FechaCreacion = DateTime.UtcNow; 
            await _repositorio.AgregarAsync(cancha);
        }

        public async Task ActualizarAsync(Cancha cancha)
        {
            var canchaExistente = await _repositorio.ObtenerPorIdAsync(cancha.IdCancha);
            if (canchaExistente == null)
                return;

            canchaExistente.Nombre = cancha.Nombre;
            canchaExistente.Ubicacion = cancha.Ubicacion;
            canchaExistente.Capacidad = cancha.Capacidad;
            canchaExistente.TipoSuperficie = cancha.TipoSuperficie;
            canchaExistente.Estado = cancha.Estado;

            // Si la fecha original no tiene zona, se normaliza a UTC
            if (canchaExistente.FechaCreacion.Kind == DateTimeKind.Unspecified)
            {
                canchaExistente.FechaCreacion = DateTime.SpecifyKind(canchaExistente.FechaCreacion, DateTimeKind.Utc);
            }

            await _repositorio.ActualizarAsync(canchaExistente);
        }



        public async Task EliminarAsync(int id)
        {
            var entidad = await _repositorio.ObtenerPorIdAsync(id);
            if (entidad != null)
                await _repositorio.EliminarAsync(entidad);
        }
    }
}
