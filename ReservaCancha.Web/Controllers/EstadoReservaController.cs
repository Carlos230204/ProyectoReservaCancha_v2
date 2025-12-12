using Microsoft.AspNetCore.Mvc;
using ReservaCancha.LogicaNegocio.Interfaces;
using ReservaCancha.Entidades.Core;
using System.Threading.Tasks;

namespace ReservaCancha.Web.Controllers
{
    public class EstadoReservaController : Controller
    {
        private readonly IEstadoReservaServicio _servicio;

        public EstadoReservaController(IEstadoReservaServicio servicio)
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
        public async Task<IActionResult> Create(EstadoReserva estado)
        {
            if (!ModelState.IsValid) return View(estado);
            await _servicio.CrearAsync(estado);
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
        public async Task<IActionResult> Edit(EstadoReserva estado)
        {
            if (!ModelState.IsValid) return View(estado);
            await _servicio.ActualizarAsync(estado);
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
    }
}
