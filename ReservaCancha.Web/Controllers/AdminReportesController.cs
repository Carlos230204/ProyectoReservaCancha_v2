using Microsoft.AspNetCore.Mvc;
using ReservaCancha.LogicaNegocio.Interfaces;
using ReservaCancha.LogicaNegocio.Servicios;
using System;
using System.Threading.Tasks;

namespace ReservaCancha.Web.Controllers
{
    public class AdminReportesController : Controller
    {
        private readonly IReportesService _reportesService;
        private readonly DashboardPdfService _dashboardPdfService;

        public AdminReportesController(
            IReportesService reportesService,
            DashboardPdfService dashboardPdfService)
        {
            _reportesService = reportesService;
            _dashboardPdfService = dashboardPdfService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        // Endpoint JSON para Dashboard
        [HttpGet]
        public async Task<IActionResult> GetData()
        {
            var data = await _reportesService.ObtenerDatosDashboardAsync();
            return Json(new { ok = true, data });
        }

        // 🔥 Exportar PDF del Dashboard
        [HttpGet]
        public async Task<IActionResult> ExportarDashboardPdf()
        {
            string administrador = User.Identity?.Name ?? "Administrador";

            var pdf = await _dashboardPdfService.GenerarPdfDashboard(administrador);

            string fileName = $"Dashboard_{DateTime.Now:yyyyMMdd_HHmm}.pdf";

            return File(pdf, "application/pdf", fileName);
        }

        // (Opcional) futura exportación Excel
        [HttpGet]
        public IActionResult ExportarExcel()
        {
            return Content("Exportar Excel próximamente.");
        }
    }
}
