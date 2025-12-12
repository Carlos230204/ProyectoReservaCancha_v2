using Microsoft.EntityFrameworkCore;
using ReservaCancha.AccesoDatos.Contexto;
using ReservaCancha.AccesoDatos.Interfaces;
using ReservaCancha.Entidades.Core;

namespace ReservaCancha.AccesoDatos.Repositorios
{
    public class RolRepositorio : RepositorioGenerico<Rol>, IRolRepositorio
    {
        public RolRepositorio(ReservaCanchaContext context) : base(context) { }
    }
}
