using Microsoft.EntityFrameworkCore;
using ReservaCancha.AccesoDatos.Contexto;
using ReservaCancha.AccesoDatos.Interfaces;
using ReservaCancha.Entidades.Core;

namespace ReservaCancha.AccesoDatos.Repositorios
{
    public class UsuarioRepositorio : RepositorioGenerico<Usuario>, IUsuarioRepositorio
    {
        private readonly ReservaCanchaContext _context;

        public UsuarioRepositorio(ReservaCanchaContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Usuario>> ObtenerTodosAsync()
        {
            return await _context.Usuarios
                .Include(u => u.Rol)
                .ToListAsync();
        }

        public async Task<Usuario?> ObtenerPorCorreoAsync(string correo)
        {
            return await _context.Usuarios
                .Include(u => u.Rol)
                .FirstOrDefaultAsync(u => u.Correo == correo);
        }

        public async Task CrearAsync(Usuario usuario)
        {
            await _context.Usuarios.AddAsync(usuario);
            await _context.SaveChangesAsync();
        }
    }
}
