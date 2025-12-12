using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReservaCancha.LogicaNegocio.DTOs
{
    public class MetricasGlobalesDTO
    {
        public int TotalReservas { get; set; }
        public int TotalPagas { get; set; }
        public int TotalGratuitas { get; set; }
        public int TotalCanceladas { get; set; }
        public int TotalAprobadas { get; set; }
        public decimal TotalRecaudado { get; set; }
    }
}