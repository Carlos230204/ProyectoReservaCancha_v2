using Microsoft.EntityFrameworkCore;
using ReservaCancha.AccesoDatos.Contexto;
using ReservaCancha.AccesoDatos.Interfaces;
using ReservaCancha.Entidades.Core;

namespace ReservaCancha.AccesoDatos.Repositorios
{
    public class CanchaRepositorio : RepositorioGenerico<Cancha>, ICanchaRepositorio
    {
        private readonly ReservaCanchaContext _context;
        public CanchaRepositorio(ReservaCanchaContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Cancha>> ObtenerDisponiblesAsync()
        {
            return await BuscarAsync(c => c.Estado == "Disponible");
        }
    }
}