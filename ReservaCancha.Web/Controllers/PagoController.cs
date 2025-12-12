using Microsoft.AspNetCore.Mvc;
using ReservaCancha.LogicaNegocio.Interfaces;
using ReservaCancha.Entidades.Core;
using System.Threading.Tasks;

namespace ReservaCancha.Web.Controllers
{
    public class PagoController : Controller
    {
        private readonly IPagoServicio _servicio;

        public PagoController(IPagoServicio servicio)
        {
            _servicio = servicio;
        }

        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Pago pago)
        {
            if (!ModelState.IsValid) return View(pago);
            await _servicio.RegistrarAsync(pago);
            return RedirectToAction("Index", "Reserva");
        }

        public async Task<IActionResult> Verificar(int idPago, int idAdmin, bool aprobado)
        {
            await _servicio.VerificarAsync(idPago, idAdmin, aprobado);
            return RedirectToAction(nameof(Index), "Reserva");
        }

        public async Task<IActionResult> Index()
        {
            return View();
        }
    }
}
