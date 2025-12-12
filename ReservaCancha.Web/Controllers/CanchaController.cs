using Microsoft.AspNetCore.Mvc;
using ReservaCancha.LogicaNegocio.Interfaces;
using ReservaCancha.Entidades.Core;
using System;
using System.Threading.Tasks;

namespace ReservaCancha.Web.Controllers
{
    public class CanchaController : Controller
    {
        private readonly ICanchaServicio _servicio;

        public CanchaController(ICanchaServicio servicio)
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
        public async Task<IActionResult> Create(Cancha cancha)
        {
            if (!ModelState.IsValid) return View(cancha);

            cancha.FechaCreacion = DateTime.UtcNow;

            await _servicio.CrearAsync(cancha);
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
        public async Task<IActionResult> Edit(Cancha cancha)
        {
            if (!ModelState.IsValid)
                return View(cancha);

            // Recuperar la cancha original desde la base de datos
            var canchaOriginal = await _servicio.ObtenerPorIdAsync(cancha.IdCancha);
            if (canchaOriginal == null)
                return NotFound();

            // Mantener la fecha de creación original
            cancha.FechaCreacion = canchaOriginal.FechaCreacion;

            // Actualizar la cancha
            await _servicio.ActualizarAsync(cancha);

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
            return View("DeleteConfirmed");
        }


    }
}
