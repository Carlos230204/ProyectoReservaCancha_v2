using Microsoft.AspNetCore.Mvc;
using ReservaCancha.LogicaNegocio.Interfaces;
using ReservaCancha.Entidades.Core;
using System.Threading.Tasks;

namespace ReservaCancha.Web.Controllers
{
    public class HistorialReservaController : Controller
    {
        private readonly IHistorialReservaServicio _servicio;

        public HistorialReservaController(IHistorialReservaServicio servicio)
        {
            _servicio = servicio;
        }

        public async Task<IActionResult> Index() => View(await _servicio.ObtenerTodosAsync());

        public async Task<IActionResult> Details(int id)
        {
            var item = await _servicio.ObtenerPorIdAsync(id);
            if (item == null) return NotFound();
            return View(item);
        }

        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(HistorialReserva historial)
        {
            if (!ModelState.IsValid) return View(historial);
            await _servicio.CrearAsync(historial);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var item = await _servicio.ObtenerPorIdAsync(id);
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _servicio.EliminarAsync(id);
            return RedirectToAction(nameof(Index));
        }

        // Si quieres ver historial por reserva:
        public async Task<IActionResult> PorReserva(int idReserva)
        {
            var lista = await _servicio.ObtenerPorReservaAsync(idReserva);
            return View("Index", lista);
        }
    }
}
