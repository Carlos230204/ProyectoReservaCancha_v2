using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReservaCancha.LogicaNegocio.DTOs
{
    public class ReservasPorDiaDTO
    {
        public DateOnly Fecha { get; set; }
        public int Cantidad { get; set; }
    }
}
