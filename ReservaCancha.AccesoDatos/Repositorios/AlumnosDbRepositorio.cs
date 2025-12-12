using Microsoft.EntityFrameworkCore;
using ReservaCancha.AccesoDatos.Contexto;
using ReservaCancha.AccesoDatos.Interfaces;
using ReservaCancha.Entidades.Core;

namespace ReservaCancha.AccesoDatos.Repositorios
{
    public class AlumnosDbRepositorio : RepositorioGenerico<AlumnosDb>, IAlumnosDbRepositorio
    {
        private readonly ReservaCanchaContext _context;

        public AlumnosDbRepositorio(ReservaCanchaContext context) : base(context)
        {
            _context = context;
        }

        public async Task<AlumnosDb?> ObtenerPorCodigoAsync(string codigoAlumno)
        {
            return await _context.Alumnos
                     .Include(a => a.Facultad)
                     .FirstOrDefaultAsync(a => a.CodigoAlumno == codigoAlumno);
        }
    }
}
