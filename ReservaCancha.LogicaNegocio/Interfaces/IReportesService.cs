using ReservaCancha.LogicaNegocio.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ReservaCancha.LogicaNegocio.Interfaces
{
    public interface IReportesService
    {
        Task<MetricasGlobalesDTO> ObtenerMetricasGlobalesAsync();
        Task<IEnumerable<ReservaPorCanchaDTO>> ObtenerReservasPorCanchaAsync(int top = 10);
        Task<IEnumerable<TopAlumnoDTO>> ObtenerTopAlumnosAsync(int top = 10);
        Task<IEnumerable<ReservasPorHoraDTO>> ObtenerReservasPorHoraAsync();
        Task<IEnumerable<ReservasPorDiaDTO>> ObtenerReservasPorDiaAsync(int dias = 30);
        Task<CancelacionesDTO> ObtenerCancelacionesPorTipoAsync();
        Task<IEnumerable<OcupacionDTO>> ObtenerOcupacionPorDiaHoraAsync();
        Task<decimal> ObtenerPorcentajeGratuitasSolapadasAsync();
        Task<object> ObtenerDatosDashboardAsync();
    }
}