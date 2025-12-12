using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReservaCancha.LogicaNegocio.DTOs
{
    public class DashboardDTO
    {
        public MetricasGlobalesDTO Metricass { get; set; } = new MetricasGlobalesDTO();
        public IEnumerable<ReservaPorCanchaDTO> PorCancha { get; set; } = new List<ReservaPorCanchaDTO>();
        public IEnumerable<TopAlumnoDTO> TopAlumnos { get; set; } = new List<TopAlumnoDTO>();
        public IEnumerable<ReservasPorHoraDTO> PorHora { get; set; } = new List<ReservasPorHoraDTO>();
        public IEnumerable<ReservasPorDiaDTO> PorDia { get; set; } = new List<ReservasPorDiaDTO>();
        public CancelacionesDTO Cancelaciones { get; set; } = new CancelacionesDTO();
        public IEnumerable<OcupacionDTO> Ocupacion { get; set; } = new List<OcupacionDTO>();
        public decimal PorcentajeGratuitasSolapadas { get; set; }
    }
}