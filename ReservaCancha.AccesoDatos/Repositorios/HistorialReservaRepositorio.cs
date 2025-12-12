using Microsoft.EntityFrameworkCore;
using ReservaCancha.AccesoDatos.Contexto;
using ReservaCancha.AccesoDatos.Interfaces;
using ReservaCancha.Entidades.Core;

namespace ReservaCancha.AccesoDatos.Repositorios
{
    public class HistorialReservaRepositorio : RepositorioGenerico<HistorialReserva>, IHistorialReservaRepositorio
    {
        private readonly ReservaCanchaContext _context;
        public HistorialReservaRepositorio(ReservaCanchaContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<HistorialReserva>> ObtenerPorUsuarioAsync(int idUsuario)
        {
            return await _context.HistorialReservas
                .Include(h => h.Reserva)
                .Where(h => h.Reserva!.IdUsuario == idUsuario)
                .ToListAsync();
        }
    }
}
