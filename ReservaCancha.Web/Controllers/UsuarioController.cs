using Microsoft.AspNetCore.Mvc;
using ReservaCancha.LogicaNegocio.Interfaces;
using ReservaCancha.Entidades.Core;
using System.Threading.Tasks;
using System.Linq;
using System;

namespace ReservaCancha.Web.Controllers
{
    public class UsuarioController : Controller
    {
        private readonly IUsuarioServicio _servicio;

        public UsuarioController(IUsuarioServicio servicio)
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
        public async Task<IActionResult> Create(Usuario usuario)
        {
            try
            {
                // Validar contraseña
                if (string.IsNullOrWhiteSpace(usuario.Contrasena))
                {
                    ModelState.AddModelError("Contrasena", "La contraseña es obligatoria.");
                }

                // Forzar rol de administrador
                usuario.IdRol = 4;

                Console.WriteLine("Contraseña recibida desde el formulario: " + (usuario.Contrasena ?? "null"));

                if (ModelState.IsValid)
                {
                    usuario.FechaRegistro = DateTime.UtcNow;
                    usuario.Contrasena = usuario.Contrasena?.Trim();

                    await _servicio.CrearAsync(usuario);

                    TempData["Exito"] = "Administrador creado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    Console.WriteLine("ModelState inválido:");
                    foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
                        Console.WriteLine($" - {error.ErrorMessage}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR al crear usuario: {ex.Message}");
                if (ex.InnerException != null)
                    Console.WriteLine($"   → Inner: {ex.InnerException.Message}");
                TempData["Error"] = "No se pudo crear el administrador. Revise la consola para más detalles.";
            }

            return View(usuario);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var usuario = await _servicio.ObtenerPorIdAsync(id);
            if (usuario == null) return NotFound();

            usuario.Contrasena = null;
            return View(usuario);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Usuario usuario)
        {
            var existente = await _servicio.ObtenerPorIdAsync(usuario.IdUsuario);
            if (existente == null) return NotFound();

            if (ModelState.IsValid)
            {
                existente.Activo = usuario.Activo;

                // Solo se permite cambiar la contraseña y el estado
                if (!string.IsNullOrWhiteSpace(usuario.Contrasena))
                    existente.Contrasena = usuario.Contrasena?.Trim();

                try
                {
                    await _servicio.ActualizarAsync(existente);
                    TempData["Exito"] = "Usuario actualizado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (ArgumentException ex)
                {
                    // Error controlado (misma contraseña)
                    ModelState.AddModelError("Contrasena", ex.Message);
                }
                catch (Exception ex)
                {
                    // Cualquier otro error inesperado
                    Console.WriteLine($"[ERROR Edit] {ex}");
                    TempData["Error"] = "No se pudo actualizar el usuario. Revise la consola.";
                }
            }

            return View(usuario);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var item = await _servicio.ObtenerPorIdAsync(id);
            if (item == null) return NotFound();

            // Cargar el rol del usuario
            var rolServicio = HttpContext.RequestServices.GetService<IRolServicio>();
            if (rolServicio != null && item.IdRol > 0)
            {
                item.Rol = await rolServicio.ObtenerPorIdAsync(item.IdRol);
            }

            return View(item);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _servicio.EliminarAsync(id);
            TempData["Exito"] = "Usuario eliminado correctamente.";
            return RedirectToAction(nameof(Index));
        }

        // LOGIN
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string correo, string contrasena)
        {
            var usuario = await _servicio.AutenticarAsync(correo, contrasena);
            if (usuario == null)
            {
                ModelState.AddModelError("", "Credenciales inválidas");
                return View("Login");
            }

            return RedirectToAction("Index", "Reserva");
        }

        public IActionResult Login() => View();
    }
}
