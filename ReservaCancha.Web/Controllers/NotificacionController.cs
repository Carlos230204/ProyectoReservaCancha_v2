using Microsoft.AspNetCore.Mvc;
using ReservaCancha.LogicaNegocio.Interfaces;
using ReservaCancha.Entidades.Core;
using System.Threading.Tasks;
using System.Linq;

namespace ReservaCancha.Web.Controllers
{
    public class NotificacionController : Controller
    {
        private readonly INotificacionServicio _notiServicio;
        private readonly IReservaServicio _reservaServicio;

        public NotificacionController(
            INotificacionServicio notiServicio,
            IReservaServicio reservaServicio)
        {
            _notiServicio = notiServicio;
            _reservaServicio = reservaServicio;
        }

        public async Task<IActionResult> Index()
        {
            var model = await _notiServicio.ObtenerTodasAsync();
            return View("Notificacion", model);
        }

        public async Task<IActionResult> Details(int id)
        {
            var item = await _notiServicio.ObtenerPorIdAsync(id);
            if (item == null) return NotFound();
            return View(item);
        }

        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Notificacion notificacion)
        {
            if (!ModelState.IsValid) return View(notificacion);
            await _notiServicio.CrearAsync(notificacion);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> MarcarEnviada(int id)
        {
            await _notiServicio.MarcarComoEnviadaAsync(id);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> PendientesPorUsuario(int idUsuario)
        {
            var lista = await _notiServicio.ObtenerPendientesPorUsuarioAsync(idUsuario);
            return View("Index", lista);
        }

        [HttpGet]
        public async Task<IActionResult> PendientesJson()
        {
            if (!User.Identity?.IsAuthenticated ?? true)
                return Json(new { ok = false, error = "No autenticado" });

            var claim = User.FindFirst("IdUsuario");
            if (claim == null) return Json(new { ok = false, error = "Sin idUsuario" });

            if (!int.TryParse(claim.Value, out int idUsuario))
                return Json(new { ok = false, error = "idUsuario inválido" });

            var lista = await _notiServicio.ObtenerPendientesPorUsuarioAsync(idUsuario);

            var salida = lista.Select(n => new
            {
                n.IdNotificacion,
                n.IdReserva,
                Mensaje = n.Mensaje,
                Tipo = n.Tipo,
                Fecha = (n.Fecha == default) ? null : n.Fecha.ToString("yyyy-MM-ddTHH:mm:ss"),
                n.Enviado
            }).OrderByDescending(x => x.Fecha);

            return Json(new { ok = true, data = salida });
        }

        [HttpPost]
        public async Task<IActionResult> MarcarEnviadaJson([FromBody] dynamic body)
        {
            int id = 0;
            try
            {
                id = (int)body.id;
            }
            catch
            {
                return Json(new { ok = false, error = "Id inválido" });
            }

            if (!User.Identity?.IsAuthenticated ?? true)
                return Json(new { ok = false, error = "No autenticado" });

            await _notiServicio.MarcarComoEnviadaAsync(id);
            return Json(new { ok = true });
        }

        [HttpGet]
        public async Task<IActionResult> DetalleReservaJson(int idReserva)
        {
            if (idReserva <= 0) return Json(new { ok = false, error = "IdReserva inválido" });

            var r = await _reservaServicio.ObtenerPorIdAsync(idReserva);

            if (r == null) return Json(new { ok = false, error = "Reserva no encontrada" });

            // Pago
            var pago = r.Pago != null ? new
            {
                Monto = r.Pago.Monto,
                EstadoPago = r.Pago.EstadoPago,
                ComprobantePdf = r.Pago.ComprobantePdf,
                FechaPago = r.Pago.FechaPago.ToString()
            } : null;

            // Horario y Cancha
            object horarioObj = null;
            if (r.Horario != null)
            {
                horarioObj = new
                {
                    IdHorario = r.Horario.IdHorario,
                    Fecha = r.Horario.Fecha.ToString("yyyy-MM-dd"),
                    HoraInicio = r.Horario.HoraInicio.ToString("HH:mm"),
                    HoraFin = r.Horario.HoraFin.ToString("HH:mm"),
                    Cancha = r.Horario.Cancha != null ? new
                    {
                        IdCancha = r.Horario.Cancha.IdCancha,
                        Nombre = r.Horario.Cancha.Nombre,
                        Ubicacion = r.Horario.Cancha.Ubicacion
                    } : null
                };
            }

            // EstadoReserva y Usuario
            var estadoNombre = r.EstadoReserva?.NombreEstado ?? (r.IdEstadoR?.ToString() ?? "—");
            var usuarioNombre = r.Usuario != null ? new { r.Usuario.IdUsuario, Nombre = $"{r.Usuario.Nombre} {r.Usuario.Apellidos}" } : null;

            var salida = new
            {
                IdReserva = r.IdReserva,
                Fecha = r.Fecha.ToString("yyyy-MM-dd"),
                HoraInicio = r.HoraInicio.ToString("HH:mm"),
                HoraFin = r.HoraFin.ToString("HH:mm"),
                IdUsuario = r.IdUsuario,
                Usuario = usuarioNombre,
                EsDePago = r.EsDePago,
                EsCampeonato = r.EsCampeonato,
                CreadoEn = r.CreadoEn.ToString("yyyy-MM-dd HH:mm"),
                Estado = estadoNombre,
                Horario = horarioObj,
                Pago = pago
            };

            return Json(new { ok = true, data = salida });
        }

        [HttpGet]
        public async Task<IActionResult> DetalleReservaPartial(int idReserva)
        {
            if (idReserva <= 0) return Content("<p style='color:red;'>Id reserva inválido.</p>");

            var reserva = await _reservaServicio.ObtenerPorIdAsync(idReserva);

            if (reserva == null) return Content("<p style='color:red;'>Reserva no encontrada.</p>");

            return PartialView("~/Views/Reserva/_DetailsPartial.cshtml", reserva);
        }
    }
}
