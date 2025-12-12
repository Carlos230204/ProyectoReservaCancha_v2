using Microsoft.AspNetCore.Mvc;
using ReservaCancha.Entidades.Core;
using ReservaCancha.LogicaNegocio.Interfaces;
using System.Threading.Tasks;

namespace ReservaCancha.Web.Controllers
{
    public class RegistroController : Controller
    {
        private readonly IAlumnoServicio _alumnoServicio;
        private readonly IFacultadServicio _facultadServicio;
        private readonly IUsuarioServicio _usuarioServicio;
        private readonly IRolServicio _rolServicio;

        public RegistroController(
            IAlumnoServicio alumnoServicio,
            IFacultadServicio facultadServicio,
            IUsuarioServicio usuarioServicio,
            IRolServicio rolServicio)
        {
            _alumnoServicio = alumnoServicio;
            _facultadServicio = facultadServicio;
            _usuarioServicio = usuarioServicio;
            _rolServicio = rolServicio;
        }

        // GET: Registro
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        // POST: Registro/VerificarCodigo
        [HttpPost]
        public async Task<IActionResult> VerificarCodigo(string codigoAlumno)
        {
            if (string.IsNullOrEmpty(codigoAlumno))
            {
                ViewBag.Error = "Debe ingresar un código de alumno.";
                return View("Index");
            }

            // Buscar alumno en la tabla AlumnosDb
            var alumno = await _alumnoServicio.ObtenerPorCodigoAsync(codigoAlumno);
            if (alumno == null)
            {
                ViewBag.Error = "Código de alumno no encontrado.";
                return View("Index");
            }

            // Obtener facultad del alumno
            var facultad = await _facultadServicio.ObtenerPorIdAsync(alumno.IdFacultad);

            // Pasar datos a la vista de confirmación
            ViewBag.Alumno = alumno;
            ViewBag.Facultad = facultad?.Nombre ?? "";
            return View("ConfirmarDatos");
        }

        // POST: Registro/CrearCuenta
        [HttpPost]
        public async Task<IActionResult> CrearCuenta(int idAlumno)
        {
            // Obtener el alumno por Id
            var alumno = await _alumnoServicio.ObtenerPorIdAsync(idAlumno);
            if (alumno == null)
            {
                ViewBag.Error = "Alumno no encontrado.";
                return RedirectToAction("Index");
            }

            // Verificar si ya existe usuario con este correo
            var usuarioExistente = await _usuarioServicio.AutenticarAsync(alumno.CorreoInstitucional, alumno.CodigoAlumno);
            if (usuarioExistente != null)
            {
                ViewBag.Error = "Ya existe un usuario registrado con este correo.";
                return RedirectToAction("Index");
            }

            // Determinar el rol según la facultad
            Rol rolAlumno;
            if (alumno.IdFacultad == 19)
                rolAlumno = await _rolServicio.ObtenerPorDescripcionAsync("Alumnos FISI");
            else
                rolAlumno = await _rolServicio.ObtenerPorDescripcionAsync("Alumnos externos");

            if (rolAlumno == null)
            {
                ViewBag.Error = "No se encontró el rol correspondiente al alumno.";
                return RedirectToAction("Index");
            }

            // Crear nuevo usuario
            var nuevoUsuario = new Usuario
            {
                IdRol = rolAlumno.IdRol,
                Codigo = alumno.CodigoAlumno,
                Nombre = alumno.NombreCompleto.Split(' ')[0],
                Apellidos = alumno.NombreCompleto.Contains(' ')
                    ? alumno.NombreCompleto.Substring(alumno.NombreCompleto.IndexOf(' ') + 1)
                    : "",
                Correo = alumno.CorreoInstitucional,
                ContrasenaHash = alumno.CodigoAlumno,
                Activo = true
            };

            await _usuarioServicio.CrearAsync(nuevoUsuario);

            ViewBag.Mensaje = $"Cuenta creada correctamente. Su contraseña inicial es su código de alumno: {alumno.CodigoAlumno}";
            return View("Exito");
        }
    }
}
