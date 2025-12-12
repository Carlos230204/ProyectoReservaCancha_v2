using Microsoft.AspNetCore.Mvc;
using ReservaCancha.Entidades.Core;
using ReservaCancha.LogicaNegocio.Interfaces;
using ReservaCancha.LogicaNegocio.Servicios;
using System.Threading.Tasks;

namespace ReservaCancha.Web.Controllers
{
    public class ReservaController : Controller
    {
        private readonly IReservaServicio _servicio;
        private readonly IHorarioServicio _horarioServicio;
        private readonly ICanchaServicio _canchaServicio;
        private readonly IPagoServicio _pagoServicio;
        private readonly INotificacionServicio _notiServicio;

        public ReservaController(
            IReservaServicio servicio,
            IHorarioServicio horarioServicio,
            ICanchaServicio canchaServicio,
            IPagoServicio pagoServicio,
            INotificacionServicio notiServicio)
        {
            _servicio = servicio;
            _horarioServicio = horarioServicio;
            _canchaServicio = canchaServicio;
            _pagoServicio = pagoServicio;
            _notiServicio = notiServicio;
        }

        public async Task<IActionResult> Index()
        {
            var reservas = await _servicio.ObtenerTodasAsync();
            return View(reservas);
        }

        [HttpGet]
        public async Task<IActionResult> ConsultaDisponibilidad(int? idCancha = null)
        {
            // Obtener todas las canchas disponibles
            var todasCanchas = await _canchaServicio.ObtenerTodasAsync();
            var canchasDisponibles = todasCanchas
                .Where(c => c.Estado.Equals("Disponible", StringComparison.OrdinalIgnoreCase))
                .ToList();

            var canchaSeleccionada = idCancha.HasValue
                ? canchasDisponibles.FirstOrDefault(c => c.IdCancha == idCancha.Value)
                : canchasDisponibles.FirstOrDefault();

            if (canchaSeleccionada == null)
            {
                ViewBag.Canchas = canchasDisponibles;
                ViewBag.Reservas = "[]";
                return View("ConsultaDisponibilidad");
            }

            var reservas = await _servicio.ObtenerTodasAsync();
            var reservasCancha = reservas
                .Where(r => r.Horario != null
                            && r.Horario.Cancha.IdCancha == canchaSeleccionada.IdCancha
                            && r.IdEstadoR == 2)
                .Select(r => new
                {
                    Fecha = r.Fecha.ToString("yyyy-MM-dd"),
                    HoraInicio = r.HoraInicio.ToString("HH:mm"),
                    HoraFin = r.HoraFin.ToString("HH:mm"),
                    r.EsDePago
                })
                .ToList();

            // Enviar datos a la vista
            ViewBag.Canchas = canchasDisponibles;
            ViewBag.IdCanchaSeleccionada = canchaSeleccionada.IdCancha;
            ViewBag.Reservas = System.Text.Json.JsonSerializer.Serialize(reservasCancha);

            return View("ConsultaDisponibilidad");
        }

        [HttpGet]
        public async Task<IActionResult> ConsultaDisponibilidadPago(int? idCancha = null)
        {
            // Cargar todas las canchas y seleccionar las disponibles
            var todasCanchas = await _canchaServicio.ObtenerTodasAsync();
            var canchasDisponibles = todasCanchas
                .Where(c => c.Estado != null && c.Estado.Equals("Disponible", StringComparison.OrdinalIgnoreCase))
                .ToList();

            // Seleccionar cancha (si se pasa idCancha o la primera disponible)
            var canchaSeleccionada = idCancha.HasValue
                ? canchasDisponibles.FirstOrDefault(c => c.IdCancha == idCancha.Value)
                : canchasDisponibles.FirstOrDefault();

            // Obtener reservas (aprobadas y de pago) con formato para el calendario
            var reservas = await _servicio.ObtenerTodasAsync();
            var reservasPago = reservas
                .Where(r => r.IdEstadoR == 2 &&
                            r.EsDePago &&
                            r.Horario?.Cancha?.IdCancha == canchaSeleccionada.IdCancha)
                .Select(r => new
                {
                    Fecha = r.Fecha.ToString("yyyy-MM-dd"),
                    HoraInicio = r.HoraInicio.ToString("HH:mm"),
                    HoraFin = r.HoraFin.ToString("HH:mm"),
                    EsDePago = r.EsDePago
                })
                .ToList();

            // Pasar a la vista
            ViewBag.Canchas = canchasDisponibles;
            ViewBag.IdCanchaSeleccionada = canchaSeleccionada?.IdCancha ?? 0;
            ViewBag.Reservas = System.Text.Json.JsonSerializer.Serialize(reservasPago);

            return View("ConsultaDisponibilidadPago");
        }

        [HttpGet]
        public async Task<IActionResult> CreateGratuito(int horaInicio, int horaFin, int idCancha, DateTime fecha)
        {
            var canchaSeleccionada = await _canchaServicio.ObtenerPorIdAsync(idCancha);

            if(canchaSeleccionada == null)
                return RedirectToAction(nameof(ConsultaDisponibilidadPago));

            ViewBag.Cancha = canchaSeleccionada;
            ViewBag.HoraInicio = horaInicio;
            ViewBag.HoraFin = horaFin;
            ViewBag.Fecha = fecha.ToString("yyyy-MM-dd");

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateGratuito(DateTime fecha, int horaInicio, int horaFin, bool esCampeonato, int idCancha)
        {
            if (!User.HasClaim(c => c.Type == "IdUsuario"))
            {
                TempData["Error"] = "Usuario no autenticado.";
                return RedirectToAction("ConsultaDisponibilidad");
            }

            var idUsuario = int.Parse(User.FindFirst("IdUsuario")!.Value);

            // Crear el horario asociado
            var nuevoHorario = new Horario
            {
                IdCancha = idCancha,
                Fecha = DateOnly.FromDateTime(fecha),
                HoraInicio = new TimeOnly(horaInicio, 0),
                HoraFin = new TimeOnly(horaFin, 0),
                Disponible = true
            };

            await _horarioServicio.CrearAsync(nuevoHorario);
            var horarioCreado = await _horarioServicio.ObtenerPorIdAsync(nuevoHorario.IdHorario);

            // Crear la reserva
            var reserva = new Reserva
            {
                IdUsuario = idUsuario,
                IdEstadoR = 1, // Pendiente
                IdHorario = horarioCreado.IdHorario,
                Fecha = horarioCreado.Fecha,
                HoraInicio = horarioCreado.HoraInicio,
                HoraFin = horarioCreado.HoraFin,
                EsCampeonato = esCampeonato,
                EsDePago = false,
                CreadoEn = DateTime.UtcNow
            };

            await _servicio.CrearAsync(reserva);

            var cancha = (await _canchaServicio.ObtenerPorIdAsync(idCancha))?.Nombre ?? "la cancha";

            if (idUsuario > 0)
            {
                var noti = new Notificacion
                {
                    IdUsuario = idUsuario,
                    IdReserva = reserva.IdReserva,
                    Mensaje = $"Tu reserva para {cancha} el {reserva.Fecha:dd/MM/yyyy} de {reserva.HoraInicio:HH:mm} a {reserva.HoraFin:HH:mm} ha sido registrada y está en estado PENDIENTE.",
                    Tipo = "Pendiente",
                    Enviado = false,
                    Fecha = DateTime.UtcNow
                };
                await _notiServicio.CrearAsync(noti);
            }

            TempData["Mensaje"] = "Reserva gratuita creada correctamente (pendiente de aprobación).";
            return RedirectToAction("ConsultaDisponibilidad", new { idCancha });
        }

        [HttpGet]
        public async Task<IActionResult> CreatePago(int horaInicio, int horaFin, int idCancha, DateTime fecha)
        {
            var canchaSeleccionada = await _canchaServicio.ObtenerPorIdAsync(idCancha);

            if (canchaSeleccionada == null)
                return RedirectToAction("ConsultaDisponibilidadPago");

            // Pasar datos a la vista
            ViewBag.Cancha = canchaSeleccionada;
            ViewBag.HoraInicio = horaInicio;
            ViewBag.HoraFin = horaFin;
            ViewBag.Fecha = fecha.ToString("yyyy-MM-dd");

            var canchas = await _canchaServicio.ObtenerTodasAsync();
            ViewBag.Cancha = canchaSeleccionada;

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreatePago(DateTime fecha, int horaInicio, int horaFin, bool esCampeonato, int idCancha, IFormFile archivoPago)
        {
            if (!User.HasClaim(c => c.Type == "IdUsuario"))
            {
                TempData["Error"] = "Usuario no autenticado.";
                return RedirectToAction("ConsultaDisponibilidadPago");
            }

            var idUsuario = int.Parse(User.FindFirst("IdUsuario")!.Value);

            if (archivoPago == null || archivoPago.Length == 0)
            {
                TempData["Error"] = "Debe adjuntar un archivo PDF válido.";
                return RedirectToAction("ConsultaDisponibilidadPago", new { idCancha });
            }

            // Guardar el archivo PDF en /wwwroot/Pagos
            var nombreArchivo = $"{Guid.NewGuid()}_{Path.GetFileName(archivoPago.FileName)}";
            var rutaDestino = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Pagos", nombreArchivo);
            Directory.CreateDirectory(Path.GetDirectoryName(rutaDestino)!);

            using (var stream = new FileStream(rutaDestino, FileMode.Create))
            {
                await archivoPago.CopyToAsync(stream);
            }

            // Crear el horario asociado
            var nuevoHorario = new Horario
            {
                IdCancha = idCancha,
                Fecha = DateOnly.FromDateTime(fecha),
                HoraInicio = new TimeOnly(horaInicio, 0),
                HoraFin = new TimeOnly(horaFin, 0),
                Disponible = true
            };
            await _horarioServicio.CrearAsync(nuevoHorario);
            var horarioCreado = await _horarioServicio.ObtenerPorIdAsync(nuevoHorario.IdHorario);

            // Crear la reserva (de pago, pendiente)
            var reserva = new Reserva
            {
                IdUsuario = idUsuario,
                IdEstadoR = 1,
                IdHorario = horarioCreado.IdHorario,
                Fecha = horarioCreado.Fecha,
                HoraInicio = horarioCreado.HoraInicio,
                HoraFin = horarioCreado.HoraFin,
                EsCampeonato = esCampeonato,
                EsDePago = true,
                CreadoEn = DateTime.UtcNow
            };

            await _servicio.CrearAsync(reserva);

            var cancha = (await _canchaServicio.ObtenerPorIdAsync(idCancha))?.Nombre ?? "la cancha";

            if (idUsuario > 0)
            {
                var noti = new Notificacion
                {
                    IdUsuario = idUsuario,
                    IdReserva = reserva.IdReserva,
                    Mensaje = $"Tu reserva para {cancha} el {reserva.Fecha.ToString("dd/MM/yyyy")} de {reserva.HoraInicio.ToString("HH:mm")} a {reserva.HoraFin.ToString("HH:mm")} ha sido registrada y está en estado PENDIENTE.",
                    Tipo = "Pendiente",
                    Enviado = false,
                    Fecha = DateTime.UtcNow
                };
                await _notiServicio.CrearAsync(noti);
            }

            // Crear el pago vinculado
            var pago = new Pago
            {
                IdReserva = reserva.IdReserva,
                ComprobantePdf = $"/Pagos/{nombreArchivo}",
                EstadoPago = "pendiente",
                FechaPago = DateOnly.FromDateTime(DateTime.UtcNow),
                Monto = null
            };

            await _pagoServicio.RegistrarAsync(pago);

            TempData["Mensaje"] = "Reserva de pago creada correctamente (pendiente de aprobación).";
            return RedirectToAction("ConsultaDisponibilidadPago", new { idCancha });
        }

        public async Task<IActionResult> Details(int id)
        {
            var item = await _servicio.ObtenerPorIdAsync(id);
            if (item == null) return NotFound();
            return View(item);
        }

        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Reserva reserva)
        {
            if (!ModelState.IsValid) return View(reserva);
            await _servicio.CrearAsync(reserva);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var item = await _servicio.ObtenerPorIdAsync(id);
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Reserva reserva)
        {
            if (!ModelState.IsValid) return View(reserva);
            await _servicio.ActualizarAsync(reserva);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerPorRango(DateTime? fechaInicio, DateTime? fechaFin)
        {
            var reservas = await _servicio.ObtenerPorRangoAsync(fechaInicio, fechaFin);
            return Json(reservas);
        }

        public async Task<IActionResult> Aprobar(int id)
        {
            var reserva = await _servicio.ObtenerPorIdAsync(id);
            if (reserva == null)
                return NotFound();

            if (reserva.EsDePago)
            {
                var pago = await _pagoServicio.ObtenerPorReservaIdAsync(id);
                if (pago != null)
                    ViewBag.ComprobantePdf = pago.ComprobantePdf;
            }

            return View(reserva);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AprobarConfirmed(int id)
        {
            var reservaActual = await _servicio.ObtenerPorIdAsync(id);
            if (reservaActual == null)
                return Json(new { success = false, message = "No se encontró la reserva seleccionada." });

            var todasReservas = await _servicio.ObtenerTodasAsync();

            // Buscar reservas aprobadas que se solapen con esta (misma cancha, misma fecha)
            var reservasSolapadas = todasReservas
                .Where(r =>
                    r.IdReserva != id &&
                    r.IdEstadoR == 2 &&
                    r.Horario != null &&
                    r.Horario.Cancha.IdCancha == reservaActual.Horario!.Cancha!.IdCancha &&
                    r.Fecha == reservaActual.Fecha &&
                    (r.HoraInicio < reservaActual.HoraFin && reservaActual.HoraInicio < r.HoraFin)
                )
                .ToList();

            // Si hay conflicto
            if (reservasSolapadas.Any())
            {
                var reservaPago = reservasSolapadas.FirstOrDefault(r => r.EsDePago);
                var reservaGratuita = reservasSolapadas.FirstOrDefault(r => !r.EsDePago);

                // CASO 1: Reserva actual es GRATUITA
                if (!reservaActual.EsDePago)
                {
                    // Si hay cualquier reserva aprobada (paga o gratuita), se bloquea
                    var conflicto = reservaPago ?? reservaGratuita;

                    return Json(new
                    {
                        success = false,
                        message = "Ya hay una reserva aprobada en este horario.",
                        reserva = new
                        {
                            cancha = conflicto.Horario?.Cancha?.Nombre,
                            fecha = conflicto.Fecha.ToString("dd/MM/yyyy"),
                            horaInicio = conflicto.HoraInicio.ToString("HH:mm"),
                            horaFin = conflicto.HoraFin.ToString("HH:mm"),
                            usuario = $"{conflicto.Usuario?.Nombre} {conflicto.Usuario?.Apellidos}",
                            tipo = conflicto.EsDePago ? "De Pago" : "Gratuita",
                            campeonato = conflicto.EsCampeonato ? "Sí" : "No",
                            estado = "Aprobada"
                        }
                    });
                }

                // CASO 2: Reserva actual es DE PAGO
                if (reservaPago != null)
                {
                    // Si ya hay una reserva de pago aprobada se bloquea
                    return Json(new
                    {
                        success = false,
                        message = "Ya existe una reserva de pago aprobada en este horario.",
                        reserva = new
                        {
                            cancha = reservaPago.Horario?.Cancha?.Nombre,
                            fecha = reservaPago.Fecha.ToString("dd/MM/yyyy"),
                            horaInicio = reservaPago.HoraInicio.ToString("HH:mm"),
                            horaFin = reservaPago.HoraFin.ToString("HH:mm"),
                            usuario = $"{reservaPago.Usuario?.Nombre} {reservaPago.Usuario?.Apellidos}",
                            tipo = "De Pago",
                            campeonato = reservaPago.EsCampeonato ? "Sí" : "No",
                            estado = "Aprobada"
                        }
                    });
                }

                if (reservaGratuita != null)
                {
                    return Json(new
                    {
                        success = false,
                        message = "Ya existe una reserva gratuita en este horario. ¿Deseas aprobar esta reserva de pago igualmente?",
                        reserva = new
                        {
                            cancha = reservaGratuita.Horario?.Cancha?.Nombre,
                            fecha = reservaGratuita.Fecha.ToString("dd/MM/yyyy"),
                            horaInicio = reservaGratuita.HoraInicio.ToString("HH:mm"),
                            horaFin = reservaGratuita.HoraFin.ToString("HH:mm"),
                            usuario = $"{reservaGratuita.Usuario?.Nombre} {reservaGratuita.Usuario?.Apellidos}",
                            tipo = "Gratuita",
                            campeonato = reservaGratuita.EsCampeonato ? "Sí" : "No",
                            estado = "Aprobada"
                        },
                        idReservaSolapada = reservaGratuita.IdReserva
                    });
                }
            }

            // SIN CONFLICTO
            return RedirectToAction("Aprobar", new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AprobarFinal(int id)
        {
            var reservaActual = await _servicio.ObtenerPorIdAsync(id);
            if (reservaActual == null)
            {
                TempData["Error"] = "No se encontró la reserva.";
                return RedirectToAction(nameof(Index));
            }

            // Buscar solapamientos con reservas aprobadas
            var todasReservas = await _servicio.ObtenerTodasAsync();
            var solapadas = todasReservas
                .Where(r =>
                    r.IdReserva != id &&
                    r.IdEstadoR == 2 &&
                    r.Horario != null &&
                    r.Horario.Cancha.IdCancha == reservaActual.Horario!.Cancha!.IdCancha &&
                    r.Fecha == reservaActual.Fecha &&
                    (r.HoraInicio < reservaActual.HoraFin && reservaActual.HoraInicio < r.HoraFin)
                ).ToList();

            // Si la actual es de pago, cancelar gratuitas solapadas
            if (reservaActual.EsDePago && solapadas.Any())
            {
                foreach (var r in solapadas.Where(r => !r.EsDePago))
                {
                    await _servicio.CambiarEstadoAsync(r.IdReserva, 3);

                    // crear notificación para r.IdUsuario:
                    if (r.IdUsuario.HasValue && r.IdUsuario.Value > 0)
                    {
                        var notiCancelada = new Notificacion
                        {
                            IdUsuario = r.IdUsuario.Value,
                            IdReserva = r.IdReserva,
                            Mensaje = $"Tu reserva para {r.Horario?.Cancha?.Nombre ?? "la cancha"} el {r.Fecha.ToString("dd/MM/yyyy")} ha sido CANCELADA porque se aprobó una reserva de pago en ese horario.",
                            Tipo = "Cancelada",
                            Enviado = false,
                            Fecha = DateTime.UtcNow
                        };
                        await _notiServicio.CrearAsync(notiCancelada);
                    }
                }
            }

            // Finalmente, aprobar la reserva actual
            await _servicio.CambiarEstadoAsync(id, 2);

            var reservaAprobada = await _servicio.ObtenerPorIdAsync(id);
            if (reservaAprobada != null)
            {
                var idUsuarioAprobada = reservaAprobada.IdUsuario ?? 0;
                if (idUsuarioAprobada > 0)
                {
                    var msg = $"Tu reserva para {reservaAprobada.Horario?.Cancha?.Nombre ?? "la cancha"} el {reservaAprobada.Fecha.ToString("dd/MM/yyyy")} de {reservaAprobada.HoraInicio.ToString("HH:mm")} a {reservaAprobada.HoraFin.ToString("HH:mm")} ha sido APROBADA.";
                    var n = new Notificacion
                    {
                        IdUsuario = idUsuarioAprobada,
                        IdReserva = reservaAprobada.IdReserva,
                        Mensaje = msg,
                        Tipo = "Aprobada",
                        Enviado = false,
                        Fecha = DateTime.UtcNow
                    };
                    await _notiServicio.CrearAsync(n);
                }
            }

            TempData["Mensaje"] = "Reserva aprobada correctamente.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Rechazar(int id)
        {
            var reserva = await _servicio.ObtenerPorIdAsync(id);
            if (reserva == null)
                return NotFound();

            if (reserva.EsDePago)
            {
                var pago = await _pagoServicio.ObtenerPorReservaIdAsync(id);
                if (pago != null)
                    ViewBag.ComprobantePdf = pago.ComprobantePdf;
            }

            return View(reserva);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult RechazarConfirmed(int id)
        {
            return RedirectToAction("Rechazar", new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RechazarFinal(int id)
        {
            await _servicio.CambiarEstadoAsync(id, 4);

            var reserva = await _servicio.ObtenerPorIdAsync(id);
            if (reserva != null)
            {
                var idUsuario = reserva.IdUsuario ?? 0;
                if (idUsuario > 0)
                {
                    var n = new Notificacion
                    {
                        IdUsuario = idUsuario,
                        IdReserva = reserva.IdReserva,
                        Mensaje = $"Tu reserva para {reserva.Horario?.Cancha?.Nombre ?? "la cancha"} el {reserva.Fecha.ToString("dd/MM/yyyy")} ha sido RECHAZADA.",
                        Tipo = "Rechazada",
                        Enviado = false,
                        Fecha = DateTime.UtcNow
                    };
                    await _notiServicio.CrearAsync(n);
                }
            }

            TempData["Mensaje"] = "Reserva rechazada correctamente.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Cancelar(int id)
        {
            var reserva = await _servicio.ObtenerPorIdAsync(id);
            if (reserva == null)
                return NotFound();

            if (reserva.EsDePago)
            {
                var pago = await _pagoServicio.ObtenerPorReservaIdAsync(id);
                if (pago != null)
                    ViewBag.ComprobantePdf = pago.ComprobantePdf;
            }

            return View(reserva);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CancelarConfirmed(int id)
        {
            return RedirectToAction("Cancelar", new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CancelarFinal(int id)
        {
            await _servicio.CambiarEstadoAsync(id, 3);

            var reserva = await _servicio.ObtenerPorIdAsync(id);
            if (reserva != null)
            {
                var idUsuario = reserva.IdUsuario ?? 0;
                if (idUsuario > 0)
                {
                    var n = new Notificacion
                    {
                        IdUsuario = idUsuario,
                        IdReserva = reserva.IdReserva,
                        Mensaje = $"Tu reserva para {reserva.Horario?.Cancha?.Nombre ?? "la cancha"} el {reserva.Fecha.ToString("dd/MM/yyyy")} ha sido CANCELADA.",
                        Tipo = "Cancelada",
                        Enviado = false,
                        Fecha = DateTime.UtcNow
                    };
                    await _notiServicio.CrearAsync(n);
                }
            }

            TempData["Mensaje"] = "Reserva cancelada.";
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Delete(int id)
        {
            var reserva = await _servicio.ObtenerPorIdAsync(id);
            if (reserva == null)
                return NotFound();

            if (reserva.EsDePago)
            {
                var pago = await _pagoServicio.ObtenerPorReservaIdAsync(id);
                if (pago != null)
                    ViewBag.ComprobantePdf = pago.ComprobantePdf;
            }

            return View(reserva);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            return RedirectToAction("Delete", new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteFinal(int id)
        {
            var reserva = await _servicio.ObtenerPorIdAsync(id);
            if (reserva == null)
            {
                TempData["Error"] = "No se encontró la reserva especificada.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                await _servicio.EliminarAsync(id);
                TempData["Mensaje"] = "La reserva se eliminó correctamente.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Ocurrió un error al eliminar la reserva: {ex.Message}";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> DetailsPartial(int id)
        {
            var reserva = await _servicio.ObtenerPorIdAsync(id);
            if (reserva == null)
                return Content("<p style='color:red;'>No se encontró la reserva.</p>");

            // Si es una reserva de pago, obtenemos el comprobante desde el servicio de pagos
            if (reserva.EsDePago)
            {
                var pago = await _pagoServicio.ObtenerPorReservaIdAsync(id);
                if (pago != null)
                    ViewBag.ComprobantePdf = pago.ComprobantePdf;
            }

            return PartialView("_DetailsPartial", reserva);
        }
    }
}
