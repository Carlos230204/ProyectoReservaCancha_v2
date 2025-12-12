using ReservaCancha.AccesoDatos.Interfaces;
using ReservaCancha.Entidades.Core;
using ReservaCancha.LogicaNegocio.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ReservaCancha.LogicaNegocio.Servicios
{
    public class AlumnoServicio : IAlumnoServicio
    {
        private readonly IAlumnosDbRepositorio _repositorio;

        public async Task<AlumnosDb?> ObtenerPorCodigoAsync(string codigoAlumno)
        {
            return await _repositorio.ObtenerPorCodigoAsync(codigoAlumno);
        }
        public AlumnoServicio(IAlumnosDbRepositorio repositorio)
        {
            _repositorio = repositorio;
        }

        public async Task<IEnumerable<AlumnosDb>> ObtenerTodosAsync() =>
            await _repositorio.ObtenerTodosAsync();

        public async Task<AlumnosDb?> ObtenerPorIdAsync(int id) =>
            await _repositorio.ObtenerPorIdAsync(id);

        public async Task CrearAsync(AlumnosDb alumno) =>
            await _repositorio.AgregarAsync(alumno);

        public async Task ActualizarAsync(AlumnosDb alumno) =>
            await _repositorio.ActualizarAsync(alumno);

        public async Task EliminarAsync(int id)
        {
            var entidad = await _repositorio.ObtenerPorIdAsync(id);
            if (entidad != null)
                await _repositorio.EliminarAsync(entidad);
        }
    }
}
