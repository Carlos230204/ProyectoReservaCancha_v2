using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ReservaCancha.Entidades.Core;

namespace ReservaCancha.LogicaNegocio.Interfaces
{
    public interface IAlumnoServicio
    {
        Task<IEnumerable<AlumnosDb>> ObtenerTodosAsync();
        Task<AlumnosDb?> ObtenerPorIdAsync(int id);
        Task<AlumnosDb?> ObtenerPorCodigoAsync(string codigoAlumno);
        Task CrearAsync(AlumnosDb alumno);
        Task ActualizarAsync(AlumnosDb alumno);
        Task EliminarAsync(int id);
    }
}

