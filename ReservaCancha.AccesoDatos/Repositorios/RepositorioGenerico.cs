using Microsoft.EntityFrameworkCore;
using ReservaCancha.AccesoDatos.Contexto;
using ReservaCancha.AccesoDatos.Interfaces;
using System.Linq.Expressions;

namespace ReservaCancha.AccesoDatos.Repositorios
{
    public class RepositorioGenerico<T> : IRepositorioGenerico<T> where T : class
    {
        protected readonly ReservaCanchaContext _context;
        private readonly DbSet<T> _dbSet;

        public RepositorioGenerico(ReservaCanchaContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();
        }

        public async Task<IEnumerable<T>> ObtenerTodosAsync()
        {
            return await _dbSet.ToListAsync();
        }

        public async Task<IEnumerable<T>> BuscarAsync(Expression<Func<T, bool>> predicado)
        {
            return await _dbSet.Where(predicado).ToListAsync();
        }

        public async Task<T?> ObtenerPorIdAsync(int id)
        {
            return await _dbSet.FindAsync(id);
        }

        public async Task AgregarAsync(T entidad)
        {
            await _dbSet.AddAsync(entidad);
            await _context.SaveChangesAsync();
        }

        public async Task AgregarRangoAsync(IEnumerable<T> entidades)
        {
            await _dbSet.AddRangeAsync(entidades);
            await _context.SaveChangesAsync();
        }

        public async Task ActualizarAsync(T entidad)
        {
            _context.Update(entidad);
            await _context.SaveChangesAsync();
        }

        public async Task EliminarAsync(T entidad)
        {
            _dbSet.Remove(entidad);
            await _context.SaveChangesAsync();
        }

        public async Task EliminarRangoAsync(IEnumerable<T> entidades)
        {
            _dbSet.RemoveRange(entidades);
            await _context.SaveChangesAsync();
        }
    }
}
