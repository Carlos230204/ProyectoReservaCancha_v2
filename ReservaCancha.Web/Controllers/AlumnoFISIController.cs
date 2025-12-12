using Microsoft.AspNetCore.Mvc;
using ReservaCancha.Entidades.Core;
using ReservaCancha.LogicaNegocio.Interfaces;
using ReservaCancha.LogicaNegocio.Servicios;

namespace ReservaCancha.Web.Controllers
{
    public class AlumnoFISIController : Controller
    {
        private readonly IReservaServicio _reservaServicio;
        private readonly PdfReservaService _pdfService;
        private readonly IAlumnoServicio _alumnoServicio;
        private readonly IUsuarioServicio _usuarioServicio;

        public AlumnoFISIController(IReservaServicio reservaServicio, PdfReservaService pdfService, IAlumnoServicio alumnoServicio, IUsuarioServicio usuarioServicio)
        {
            _reservaServicio = reservaServicio;
            _pdfService = pdfService;
            _alumnoServicio = alumnoServicio;
            _usuarioServicio = usuarioServicio;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Notificaciones()
        {
            return RedirectToAction("Index", "Notificacion");
        }

        [HttpGet]
        public async Task<IActionResult> MisReservas()
        {
            if (!User.HasClaim(c => c.Type == "IdUsuario"))
                return RedirectToAction("Index");

            int idUsuario = int.Parse(User.FindFirst("IdUsuario")!.Value);

            var reservas = await _reservaServicio.ObtenerTodasAsync();

            var misReservas = reservas
                .Where(r => r.IdUsuario == idUsuario)
                .OrderByDescending(r => r.Fecha)
                .ThenBy(r => r.HoraInicio)
                .ToList();

            return View(misReservas);
        }

        [HttpGet]
        public async Task<IActionResult> ExportarPdf()
        {
            if (!User.HasClaim(c => c.Type == "IdUsuario"))
                return RedirectToAction("Index");

            int idUsuario = int.Parse(User.FindFirst("IdUsuario")!.Value);

            // Obtener código del alumno desde el Claim
            string codigoAlumno = User.FindFirst("CodigoAlumno")!.Value;

            // Obtener datos completos del alumno
            var alumno = await _alumnoServicio.ObtenerPorCodigoAsync(codigoAlumno);

            if (alumno == null)
                return Content("No se pudo cargar los datos del alumno.");

            // Obtener sus reservas
            var reservas = (await _reservaServicio.ObtenerTodasAsync())
                .Where(r => r.IdUsuario == idUsuario)
                .OrderByDescending(r => r.Fecha)
                .ThenBy(r => r.HoraInicio)
                .ToList();

            // Generar PDF con información completa del alumno
            var pdfBytes = _pdfService.GenerarPdf(reservas, alumno);

            return File(pdfBytes, "application/pdf", "MisReservas.pdf");
        }

        [HttpGet]
        public async Task<IActionResult> Perfil()
        {
            if (!User.HasClaim(c => c.Type == "IdUsuario"))
                return RedirectToAction("Login", "Account");

            int idUsuario = int.Parse(User.FindFirst("IdUsuario")!.Value);
            string codigoAlumno = User.FindFirst("CodigoAlumno")!.Value;

            var usuario = await _usuarioServicio.ObtenerPorIdAsync(idUsuario);
            var alumno = await _alumnoServicio.ObtenerPorCodigoAsync(codigoAlumno);

            ViewBag.Alumno = alumno;
            ViewBag.TieneContrasena = !string.IsNullOrEmpty(usuario.ContrasenaHash);

            usuario.Contrasena = null;
            return View(usuario);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Perfil(Usuario model)
        {
            if (!User.HasClaim(c => c.Type == "IdUsuario"))
                return RedirectToAction("Login", "Account");

            var existente = await _usuarioServicio.ObtenerPorIdAsync(model.IdUsuario);
            if (existente == null)
                return NotFound();

            if (string.IsNullOrWhiteSpace(model.Contrasena))
            {
                TempData["Error"] = "Debe ingresar una nueva contraseña.";
                return RedirectToAction("Perfil");
            }

            try
            {
                existente.Contrasena = model.Contrasena;

                await _usuarioServicio.ActualizarAsync(existente);

                TempData["Exito"] = "Contraseña actualizada correctamente.";
                return RedirectToAction("Perfil");
            }
            catch (ArgumentException ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction("Perfil");
            }
        }

        [HttpPost]
        public async Task<IActionResult> ValidarContrasena(string nueva)
        {
            if (!User.HasClaim(c => c.Type == "IdUsuario"))
                return Json(new { igual = false });

            int idUsuario = int.Parse(User.FindFirst("IdUsuario")!.Value);
            var usuario = await _usuarioServicio.ObtenerPorIdAsync(idUsuario);

            bool esIgual = _usuarioServicio.VerificarContrasena(usuario.ContrasenaHash, nueva);

            return Json(new { igual = esIgual });
        }
    }
}
