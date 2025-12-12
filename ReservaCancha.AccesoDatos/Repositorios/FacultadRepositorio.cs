using ReservaCancha.AccesoDatos.Contexto;
using ReservaCancha.AccesoDatos.Interfaces;
using ReservaCancha.Entidades.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReservaCancha.AccesoDatos.Repositorios
{
    public class FacultadRepositorio : RepositorioGenerico<Facultad>, IFacultadRepositorio
    {
        public FacultadRepositorio(ReservaCanchaContext context) : base(context) { }
    }
}
