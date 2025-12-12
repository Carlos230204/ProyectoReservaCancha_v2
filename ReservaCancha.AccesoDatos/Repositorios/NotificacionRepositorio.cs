using ReservaCancha.AccesoDatos.Contexto;
using ReservaCancha.AccesoDatos.Interfaces;
using ReservaCancha.Entidades.Core;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReservaCancha.AccesoDatos.Repositorios
{
    public class NotificacionRepositorio : RepositorioGenerico<Notificacion>, INotificacionRepositorio
    {
        private readonly ReservaCanchaContext _context;
        public NotificacionRepositorio(ReservaCanchaContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Notificacion>> ObtenerNoEnviadasAsync(int idUsuario)
        {
            return await _context.Notificaciones
                .Where(n => n.IdUsuario == idUsuario && !n.Enviado)
                .ToListAsync();
        }
    }
}
