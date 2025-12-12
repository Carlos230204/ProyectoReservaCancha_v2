using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using ReservaCancha.LogicaNegocio.DTOs;
using ReservaCancha.LogicaNegocio.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ReservaCancha.LogicaNegocio.Servicios
{
    public class DashboardPdfService
    {
        private readonly IReportesService _reportesService;

        public DashboardPdfService(IReportesService reportesService)
        {
            _reportesService = reportesService;
        }

        public async Task<byte[]> GenerarPdfDashboard(string administrador)
        {
            dynamic d = await _reportesService.ObtenerDatosDashboardAsync();

            if (d == null)
                throw new InvalidOperationException("No se pudieron obtener los datos del dashboard.");

            // Mapear objeto anónimo a DTO fuerte
            var dashboard = new DashboardDTO
            {
                Metricass = d.metricas ?? new MetricasGlobalesDTO(),
                TopAlumnos = d.topAlumnos ?? new List<TopAlumnoDTO>(),
                PorCancha = d.porCancha ?? new List<ReservaPorCanchaDTO>(),
                PorHora = d.porHora ?? new List<ReservasPorHoraDTO>(),
                PorDia = d.porDia ?? new List<ReservasPorDiaDTO>(),
                Cancelaciones = d.cancelaciones ?? new CancelacionesDTO(),
                Ocupacion = d.ocupacion ?? new List<OcupacionDTO>(),
                PorcentajeGratuitasSolapadas = d.porcentajeSolapadas
            };

            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(30);
                    page.Size(PageSizes.A4);
                    page.Background(Colors.White);

                    // ENCABEZADO
                    page.Header().Row(row =>
                    {
                        row.RelativeColumn().Column(col =>
                        {
                            col.Item().Text("Reporte del Dashboard - FISI")
                                .FontSize(22).Bold();

                            col.Item().Text($"Generado por: {administrador}")
                                .FontSize(11).FontColor("#555");

                            col.Item().Text($"Fecha: {DateTime.Now:dd/MM/yyyy HH:mm}")
                                .FontSize(11).FontColor("#555");
                        });
                    });

                    // CONTENIDO
                    page.Content().Column(col =>
                    {
                        col.Item().PaddingVertical(10).Text("Resumen General")
                            .FontSize(16).Bold().FontColor("#15305f");

                        col.Item().Border(1).BorderColor("#DDD").Background("#FAFAFA").Padding(10)
                            .Column(kpi =>
                            {
                                kpi.Item().Text($"Total reservas: {dashboard.Metricass?.TotalReservas ?? 0}");
                                kpi.Item().Text($"Reservas pagas: {dashboard.Metricass?.TotalPagas ?? 0}");
                                kpi.Item().Text($"Reservas gratuitas: {dashboard.Metricass?.TotalGratuitas ?? 0}");
                                kpi.Item().Text($"Recaudado total: S/ {dashboard.Metricass?.TotalRecaudado ?? 0}");
                                kpi.Item().Text($"Canceladas: {dashboard.Metricass?.TotalCanceladas ?? 0}");
                                kpi.Item().Text($"Aprobadas: {dashboard.Metricass?.TotalAprobadas ?? 0}");
                                kpi.Item().Text($"% Gratuitas solapadas por pagas: {dashboard.PorcentajeGratuitasSolapadas}");
                            });

                        col.Item().PaddingVertical(10);

                        col.Item().Text("Top 10 Alumnos").FontSize(16).Bold();

                        col.Item().Table(table =>
                        {
                            table.ColumnsDefinition(c =>
                            {
                                c.RelativeColumn(1);
                                c.RelativeColumn(3);
                                c.RelativeColumn(1);
                            });

                            table.Header(h =>
                            {
                                h.Cell().Element(Head).Text("#").Bold();
                                h.Cell().Element(Head).Text("Alumno").Bold();
                                h.Cell().Element(Head).Text("Reservas").Bold();
                            });

                            int i = 1;
                            foreach (var a in dashboard.TopAlumnos)
                            {
                                table.Cell().Element(Cell).Text(i++.ToString());
                                table.Cell().Element(Cell).Text(a.NombreCompleto);
                                table.Cell().Element(Cell).Text(a.CantidadReservas.ToString());
                            }
                        });

                        col.Item().PaddingVertical(15);

                        col.Item().Text("Reservas por Cancha").FontSize(16).Bold();

                        col.Item().Table(table =>
                        {
                            table.ColumnsDefinition(c =>
                            {
                                c.RelativeColumn(3);
                                c.RelativeColumn(1);
                            });

                            table.Header(h =>
                            {
                                h.Cell().Element(Head).Text("Cancha").Bold();
                                h.Cell().Element(Head).Text("Reservas").Bold();
                            });

                            foreach (var c in dashboard.PorCancha)
                            {
                                table.Cell().Element(Cell).Text(c.NombreCancha);
                                table.Cell().Element(Cell).Text(c.CantidadReservas.ToString());
                            }
                        });

                        col.Item().PaddingVertical(15);

                        col.Item().Text("Heatmap (Ocupación por día y hora)").FontSize(16).Bold();

                        col.Item().Text("Solo se muestran datos tabulados").FontSize(10).Italic().FontColor("#777");

                        col.Item().Table(table =>
                        {
                            table.ColumnsDefinition(c =>
                            {
                                c.RelativeColumn(1); // día
                                c.RelativeColumn(1); // hora
                                c.RelativeColumn(1); // cantidad
                            });

                            table.Header(h =>
                            {
                                h.Cell().Element(Head).Text("Día").Bold();
                                h.Cell().Element(Head).Text("Hora").Bold();
                                h.Cell().Element(Head).Text("Ocupación").Bold();
                            });

                            foreach (var o in dashboard.Ocupacion)
                            {
                                table.Cell().Element(Cell).Text(o.DiaSemana);
                                table.Cell().Element(Cell).Text($"{o.Hora}:00");
                                table.Cell().Element(Cell).Text(o.Cantidad.ToString());
                            }
                        });
                    });

                    page.Footer().AlignCenter().Text(x =>
                    {
                        x.Span("Página ");
                        x.CurrentPageNumber();
                        x.Span(" de ");
                        x.TotalPages();
                    });

                    IContainer Head(IContainer c) =>
                        c.Background("#EEE").Padding(6);

                    IContainer Cell(IContainer c) =>
                        c.BorderBottom(1).BorderColor("#DDD").Padding(6);
                });
            });

            return document.GeneratePdf();
        }
    }
}
