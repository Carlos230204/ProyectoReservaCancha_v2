using Microsoft.AspNetCore.Mvc;
using ReservaCancha.LogicaNegocio.Interfaces;
using ReservaCancha.Entidades.Core;
using System.Threading.Tasks;

namespace ReservaCancha.Web.Controllers
{
    public class FacultadController : Controller
    {
        private readonly IFacultadServicio _servicio;

        public FacultadController(IFacultadServicio servicio)
        {
            _servicio = servicio;
        }

        public async Task<IActionResult> Index() => View(await _servicio.ObtenerTodasAsync());

        public async Task<IActionResult> Details(int id)
        {
            var item = await _servicio.ObtenerPorIdAsync(id);
            if (item == null) return NotFound();
            return View(item);
        }

        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Facultad facultad)
        {
            if (!ModelState.IsValid) return View(facultad);
            await _servicio.CrearAsync(facultad);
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
        public async Task<IActionResult> Edit(Facultad facultad)
        {
            if (!ModelState.IsValid) return View(facultad);
            await _servicio.ActualizarAsync(facultad);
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
