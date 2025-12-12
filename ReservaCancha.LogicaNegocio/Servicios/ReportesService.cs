using Microsoft.EntityFrameworkCore;
using ReservaCancha.AccesoDatos.Contexto;
using ReservaCancha.LogicaNegocio.DTOs;
using ReservaCancha.LogicaNegocio.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ReservaCancha.LogicaNegocio.Servicios
{
    public class ReportesService : IReportesService
    {
        private readonly ReservaCanchaContext _context;

        public ReportesService(ReservaCanchaContext context)
        {
            _context = context;
        }

        public async Task<MetricasGlobalesDTO> ObtenerMetricasGlobalesAsync()
        {
            var reservas = _context.Reservas.AsQueryable();

            var total = await reservas.CountAsync();
            var pagas = await reservas.CountAsync(r => r.EsDePago);
            var gratuitas = total - pagas;

            var canceladas = await reservas.CountAsync(r => r.IdEstadoR == 3);
            var aprobadas = await reservas.CountAsync(r => r.IdEstadoR == 2);

            var totalRecaudado = await _context.Pagos
                .Where(p => p.Monto.HasValue)
                .SumAsync(p => (decimal?)p.Monto) ?? 0m;

            return new MetricasGlobalesDTO
            {
                TotalReservas = total,
                TotalPagas = pagas,
                TotalGratuitas = gratuitas,
                TotalCanceladas = canceladas,
                TotalAprobadas = aprobadas,
                TotalRecaudado = totalRecaudado
            };
        }

        public async Task<IEnumerable<ReservaPorCanchaDTO>> ObtenerReservasPorCanchaAsync(int top = 10)
        {
            return await _context.Reservas
                .Include(r => r.Horario)
                    .ThenInclude(h => h.Cancha)
                .Where(r => r.Horario != null && r.Horario.Cancha != null)
                .GroupBy(r => new { r.Horario!.Cancha!.IdCancha, r.Horario.Cancha.Nombre })
                .Select(g => new ReservaPorCanchaDTO
                {
                    IdCancha = g.Key.IdCancha,
                    NombreCancha = g.Key.Nombre,
                    CantidadReservas = g.Count()
                })
                .OrderByDescending(x => x.CantidadReservas)
                .Take(top)
                .ToListAsync();
        }

        public async Task<IEnumerable<TopAlumnoDTO>> ObtenerTopAlumnosAsync(int top = 10)
        {
            return await _context.Reservas
                .Include(r => r.Usuario)
                .Where(r => r.IdUsuario != null)
                .GroupBy(r => new { r.IdUsuario, r.Usuario!.Nombre, r.Usuario.Apellidos })
                .Select(g => new TopAlumnoDTO
                {
                    IdUsuario = g.Key.IdUsuario!.Value,
                    NombreCompleto = (g.Key.Nombre + " " + g.Key.Apellidos).Trim(),
                    CantidadReservas = g.Count()
                })
                .OrderByDescending(x => x.CantidadReservas)
                .Take(top)
                .ToListAsync();
        }

        public async Task<IEnumerable<ReservasPorHoraDTO>> ObtenerReservasPorHoraAsync()
        {
            // Hora de inicio (0..23)
            return await _context.Reservas
                .GroupBy(r => r.HoraInicio.Hour)
                .Select(g => new ReservasPorHoraDTO { Hora = g.Key, Cantidad = g.Count() })
                .OrderBy(x => x.Hora)
                .ToListAsync();
        }

        public async Task<IEnumerable<ReservasPorDiaDTO>> ObtenerReservasPorDiaAsync(int dias = 30)
        {
            var desde = DateOnly.FromDateTime(DateTime.UtcNow.Date.AddDays(-dias + 1));

            // Agrupar por Fecha (DateOnly)
            return await _context.Reservas
                .Where(r => r.Fecha >= desde)
                .GroupBy(r => r.Fecha)
                .Select(g => new ReservasPorDiaDTO { Fecha = g.Key, Cantidad = g.Count() })
                .OrderBy(x => x.Fecha)
                .ToListAsync();
        }

        public async Task<CancelacionesDTO> ObtenerCancelacionesPorTipoAsync()
        {
            var canceladasPagas = await _context.Reservas.CountAsync(r => r.IdEstadoR == 3 && r.EsDePago);
            var canceladasGratuitas = await _context.Reservas.CountAsync(r => r.IdEstadoR == 3 && !r.EsDePago);

            return new CancelacionesDTO
            {
                CanceladasPagas = canceladasPagas,
                CanceladasGratuitas = canceladasGratuitas
            };
        }

        public async Task<IEnumerable<OcupacionDTO>> ObtenerOcupacionPorDiaHoraAsync()
        {
            return await _context.Reservas
                .Where(r => r.IdEstadoR == 2)
                .Select(r => new
                {
                    DiaSemana = ((int)r.Fecha.DayOfWeek == 0 ? 7 : (int)r.Fecha.DayOfWeek),
                    Hora = r.HoraInicio.Hour
                })
                .GroupBy(x => new { x.DiaSemana, x.Hora })
                .Select(g => new OcupacionDTO
                {
                    DiaSemana = g.Key.DiaSemana,
                    Hora = g.Key.Hora,
                    Cantidad = g.Count()
                })
                .ToListAsync();
        }

        public async Task<decimal> ObtenerPorcentajeGratuitasSolapadasAsync()
        {
            // reservas gratuitas que llegaron a estado "Cancelado"
            var gratuitasCanceladas = await _context.Reservas
                .Include(r => r.Horario)
                    .ThenInclude(h => h.Cancha)
                .Where(r => r.EsDePago == false && r.IdEstadoR == 3 && r.Horario != null && r.Horario.Cancha != null)
                .ToListAsync();

            if (!gratuitasCanceladas.Any()) return 0m;

            int solapadas = 0;
            foreach (var gratis in gratuitasCanceladas)
            {
                var canchaId = gratis.Horario!.Cancha!.IdCancha;
                var fecha = gratis.Fecha;
                var hora = gratis.HoraInicio;

                var existePagoAceptado = await _context.Reservas.AnyAsync(r =>
                    r.EsDePago == true &&
                    r.IdEstadoR == 2 &&
                    r.Horario != null &&
                    r.Horario.Cancha != null &&
                    r.Horario.Cancha.IdCancha == canchaId &&
                    r.Fecha == fecha &&
                    r.HoraInicio == hora
                );

                if (existePagoAceptado) solapadas++;
            }

            return Math.Round(100m * solapadas / gratuitasCanceladas.Count, 2);
        }

        public async Task<object> ObtenerDatosDashboardAsync()
        {
            var metricas = await ObtenerMetricasGlobalesAsync();
            var porCancha = await ObtenerReservasPorCanchaAsync(10);
            var topAlumnos = await ObtenerTopAlumnosAsync(10);
            var porHora = await ObtenerReservasPorHoraAsync();
            var porDia = await ObtenerReservasPorDiaAsync(30);
            var cancelaciones = await ObtenerCancelacionesPorTipoAsync();
            var ocupacion = await ObtenerOcupacionPorDiaHoraAsync();
            var porcentajeSolapadas = await ObtenerPorcentajeGratuitasSolapadasAsync();

            return new
            {
                metricas,
                porCancha,
                topAlumnos,
                porHora,
                porDia,
                cancelaciones,
                ocupacion,
                porcentajeSolapadas
            };
        }
    }
}
