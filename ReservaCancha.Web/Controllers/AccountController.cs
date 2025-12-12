using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using ReservaCancha.Entidades.Core;
using ReservaCancha.LogicaNegocio.Interfaces;

namespace ReservaCancha.Web.Controllers
{
    public class AccountController : Controller
    {
        private readonly IUsuarioServicio _usuarioServicio;
        private readonly IAlumnoServicio _alumnoServicio;
        private readonly IFacultadServicio _facultadServicio;

        public AccountController(IUsuarioServicio usuarioServicio, IAlumnoServicio alumnoServicio, IFacultadServicio facultadServicio)
        {
            _usuarioServicio = usuarioServicio;
            _alumnoServicio = alumnoServicio;
            _facultadServicio = facultadServicio;
        }

        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost]
        public async Task<IActionResult> Login(string correo, string contrasena)
        {
            var usuario = await _usuarioServicio.AutenticarAsync(correo, contrasena);
            if (usuario == null)
            {
                ViewBag.Error = "Correo o contraseña incorrectos";
                return View();
            }

            // Verificar si es alumno
            string rolFinal = usuario.Rol?.Descripcion ?? "Usuario";

            if (rolFinal.Contains("Alumno", System.StringComparison.OrdinalIgnoreCase))
            {
                // Buscar si el alumno está en la tabla alumnosdb
                var alumno = await _alumnoServicio.ObtenerPorCodigoAsync(usuario.Codigo);
                if (alumno != null)
                {
                    if (alumno.IdFacultad == 19)
                        rolFinal = "Alumno FISI";
                    else
                        rolFinal = "Alumno Externo";
                }
            }

            // Crear claims de autenticación
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, usuario.Nombre),
                new Claim("IdUsuario", usuario.IdUsuario.ToString()),
                new Claim("CodigoAlumno", usuario.Codigo ?? ""),
                new Claim("Correo", usuario.Correo ?? ""),
                new Claim(ClaimTypes.Role, rolFinal)
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identity)
            );

            // Redirigir según rol detectado
            return rolFinal switch
            {
                "Administradores" => RedirectToAction("Index", "Admin"),
                "Profesor" => RedirectToAction("Index", "Profesor"),
                "Alumno FISI" => RedirectToAction("Index", "AlumnoFISI"),
                "Alumno Externo" => RedirectToAction("Index", "AlumnoExterno"),
                _ => RedirectToAction("Login", "Account")
            };
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }
    }
}
