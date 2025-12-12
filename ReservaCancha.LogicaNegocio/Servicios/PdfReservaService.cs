using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using ReservaCancha.Entidades.Core;
using System.Collections.Generic;

namespace ReservaCancha.LogicaNegocio.Servicios
{
    public class PdfReservaService
    {
        public byte[] GenerarPdf(List<Reserva> reservas, AlumnosDb alumno)
        {
            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(30);
                    page.Background(Colors.White);
                    page.Size(PageSizes.A4);

                    // ENCABEZADO
                    page.Header().Column(col =>
                    {
                        col.Item().Text("Reporte de Reservas - FISI")
                            .FontSize(22).Bold();

                        col.Item().Text($"Generado el: {DateTime.Now:dd/MM/yyyy HH:mm}")
                            .FontSize(11)
                            .FontColor("#555");
                    });

                    // CONTENIDO
                    page.Content().Column(col =>
                    {
                        // CAJA DE DATOS DEL ALUMNO
                        col.Item().Border(1)
                            .BorderColor("#AAA")
                            .Background("#F4F4F4")
                            .Padding(10)
                            .Column(info =>
                            {
                                info.Item().Text($"Alumno: {alumno.NombreCompleto}").Bold();
                                info.Item().Text($"Código: {alumno.CodigoAlumno}");
                                info.Item().Text($"Correo institucional: {alumno.CorreoInstitucional}");
                                info.Item().Text($"Facultad: {alumno.Facultad?.Nombre ?? "—"}");
                            });

                        col.Item().PaddingVertical(10);

                        if (reservas.Count == 0)
                        {
                            col.Item().Text("No se encontraron reservas registradas.")
                                .FontSize(14).Italic().FontColor("#666");
                            return;
                        }

                        // TABLA DE RESERVAS
                        col.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(1);
                                columns.RelativeColumn(1);
                            });

                            // CABECERA
                            table.Header(header =>
                            {
                                header.Cell().Element(HeaderCell).Text("Fecha").Bold();
                                header.Cell().Element(HeaderCell).Text("Horario").Bold();
                                header.Cell().Element(HeaderCell).Text("Cancha").Bold();
                                header.Cell().Element(HeaderCell).Text("Tipo").Bold();
                                header.Cell().Element(HeaderCell).Text("Estado").Bold();
                            });

                            // FILAS
                            foreach (var r in reservas)
                            {
                                table.Cell().Element(Cell).Text(r.Fecha.ToString("dd/MM/yyyy"));
                                table.Cell().Element(Cell).Text($"{r.HoraInicio:HH:mm} - {r.HoraFin:HH:mm}");
                                table.Cell().Element(Cell).Text(r.Horario?.Cancha?.Nombre ?? "—");
                                table.Cell().Element(Cell).Text(r.EsDePago ? "De Pago" : "Gratuita");

                                string estado = r.IdEstadoR switch
                                {
                                    1 => "Pendiente",
                                    2 => "Aprobada",
                                    3 => "Cancelada",
                                    4 => "Rechazada",
                                    _ => "Desconocido"
                                };

                                table.Cell().Element(Cell).Text(estado);
                            }
                        });
                    });

                    // PIE DE PÁGINA
                    page.Footer().AlignCenter().Text(x =>
                    {
                        x.Span("Página ");
                        x.CurrentPageNumber();
                        x.Span(" de ");
                        x.TotalPages();
                    });

                    IContainer HeaderCell(IContainer c) =>
                        c.Background("#E7E7E7").Padding(6);

                    IContainer Cell(IContainer c) =>
                        c.BorderBottom(1).BorderColor("#DDD").Padding(6);
                });
            });

            return document.GeneratePdf();
        }
    }
}
