using Microsoft.EntityFrameworkCore;
using ReservaCancha.AccesoDatos.Contexto;
using ReservaCancha.AccesoDatos.Interfaces;
using ReservaCancha.Entidades.Core;

namespace ReservaCancha.AccesoDatos.Repositorios
{
    public class HorarioRepositorio : RepositorioGenerico<Horario>, IHorarioRepositorio
    {
        private readonly ReservaCanchaContext _context;
        public HorarioRepositorio(ReservaCanchaContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Horario>> ObtenerDisponiblesPorCanchaAsync(int idCancha)
        {
            return await BuscarAsync(h => h.IdCancha == idCancha && h.Disponible);
        }
    }
}
