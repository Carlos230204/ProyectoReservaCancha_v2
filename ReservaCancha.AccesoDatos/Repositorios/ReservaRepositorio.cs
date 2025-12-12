using Microsoft.EntityFrameworkCore;
using ReservaCancha.AccesoDatos.Contexto;
using ReservaCancha.AccesoDatos.Interfaces;
using ReservaCancha.Entidades.Core;

namespace ReservaCancha.AccesoDatos.Repositorios
{
    public class ReservaRepositorio : RepositorioGenerico<Reserva>, IReservaRepositorio
    {
        private readonly ReservaCanchaContext _context;
        public ReservaRepositorio(ReservaCanchaContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Reserva>> ObtenerTodasAsync()
        {
            return await ObtenerReservasConDetallesAsync();
        }

        public async Task<Reserva?> ObtenerPorIdAsync(int id)
        {
            return await _context.Reservas
                .Include(r => r.Usuario)
                .Include(r => r.EstadoReserva)
                .Include(r => r.Horario)
                    .ThenInclude(h => h.Cancha)
                .Include(r => r.Pago)
                .FirstOrDefaultAsync(r => r.IdReserva == id);
        }

        public async Task<IEnumerable<Reserva>> ObtenerReservasConDetallesAsync()
        {
            return await _context.Reservas
                .Include(r => r.Usuario)
                .Include(r => r.EstadoReserva)
                .Include(r => r.Horario)
                    .ThenInclude(h => h.Cancha)
                .Include(r => r.Pago)
                .ToListAsync();
        }


        public async Task<IEnumerable<Reserva>> ObtenerActivasPorUsuarioAsync(int idUsuario)
        {
            return await _context.Reservas
                .Include(r => r.Horario)
                .Where(r => r.IdUsuario == idUsuario && r.EstadoReserva!.NombreEstado == "Activo")
                .ToListAsync();
        }
    }
}
