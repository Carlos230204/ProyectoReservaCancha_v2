using Microsoft.EntityFrameworkCore;
using ReservaCancha.AccesoDatos.Contexto;
using ReservaCancha.AccesoDatos.Interfaces;
using ReservaCancha.Entidades.Core;

namespace ReservaCancha.AccesoDatos.Repositorios
{
    public class PagoRepositorio : RepositorioGenerico<Pago>, IPagoRepositorio
    {
        private readonly ReservaCanchaContext _context;

        public PagoRepositorio(ReservaCanchaContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Pago>> ObtenerPagosPendientesAsync()
        {
            return await _context.Pagos
                .Where(p => p.EstadoPago == "Pendiente")
                .ToListAsync();
        }
    }
}
