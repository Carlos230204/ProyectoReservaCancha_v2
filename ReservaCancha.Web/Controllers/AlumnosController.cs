using Microsoft.AspNetCore.Mvc;
using ReservaCancha.LogicaNegocio.Interfaces;
using ReservaCancha.Entidades.Core;
using System.Threading.Tasks;

namespace ReservaCancha.Web.Controllers
{
    public class AlumnosController : Controller
    {
        private readonly IAlumnoServicio _servicio;

        public AlumnosController(IAlumnoServicio servicio)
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
        public async Task<IActionResult> Create(AlumnosDb alumno)
        {
            if (!ModelState.IsValid) return View(alumno);
            await _servicio.CrearAsync(alumno);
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
        public async Task<IActionResult> Edit(AlumnosDb alumno)
        {
            if (!ModelState.IsValid) return View(alumno);
            await _servicio.ActualizarAsync(alumno);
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