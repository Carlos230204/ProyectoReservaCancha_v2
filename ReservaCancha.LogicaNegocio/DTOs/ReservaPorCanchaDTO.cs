using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReservaCancha.LogicaNegocio.DTOs
{
    public class ReservaPorCanchaDTO
    {
        public int IdCancha { get; set; }
        public string NombreCancha { get; set; } = string.Empty;
        public int CantidadReservas { get; set; }
    }
}