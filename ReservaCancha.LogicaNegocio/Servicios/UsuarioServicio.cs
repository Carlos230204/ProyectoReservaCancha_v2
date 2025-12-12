using ReservaCancha.AccesoDatos.Interfaces;
using ReservaCancha.Entidades.Core;
using ReservaCancha.LogicaNegocio.Interfaces;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System;

namespace ReservaCancha.LogicaNegocio.Servicios
{
    public class UsuarioServicio : IUsuarioServicio
    {
        private readonly IUsuarioRepositorio _repositorio;

        public UsuarioServicio(IUsuarioRepositorio repositorio)
        {
            _repositorio = repositorio;
        }

        public async Task<IEnumerable<Usuario>> ObtenerTodosAsync() =>
            await _repositorio.ObtenerTodosAsync();

        public async Task<Usuario?> ObtenerPorIdAsync(int id) =>
            await _repositorio.ObtenerPorIdAsync(id);

        // Crear usuario
        public async Task CrearAsync(Usuario usuario)
        {
            if (usuario == null)
                throw new ArgumentNullException(nameof(usuario), "El objeto usuario no puede ser nulo.");

            // Validar que haya al menos una forma de contraseña (texto plano o hash directo)
            bool tieneContrasenaTexto = !string.IsNullOrWhiteSpace(usuario.Contrasena);
            bool tieneContrasenaHash = !string.IsNullOrWhiteSpace(usuario.ContrasenaHash);

            if (!tieneContrasenaTexto && !tieneContrasenaHash)
                throw new ArgumentException("La contraseña es obligatoria al crear un usuario.");

            // Caso 1: si viene contraseña en texto (registro manual del admin)
            if (tieneContrasenaTexto)
            {
                usuario.ContrasenaHash = CalcularHash(usuario.Contrasena!.Trim());
            }
            // Caso 2: si viene solo el campo ContrasenaHash
            else if (tieneContrasenaHash)
            {
                usuario.ContrasenaHash = CalcularHash(usuario.ContrasenaHash!.Trim());
            }

            // Limpieza
            usuario.Contrasena = null;
            usuario.FechaRegistro = usuario.FechaRegistro == default
                ? DateTime.UtcNow
                : usuario.FechaRegistro;

            Console.WriteLine($"[UsuarioServicio] Creando usuario: {usuario.Correo}, Rol: {usuario.IdRol}");

            await _repositorio.AgregarAsync(usuario);
        }


        public async Task ActualizarAsync(Usuario usuario)
        {
            if (usuario == null)
                throw new ArgumentNullException(nameof(usuario));

            // Obtenemos el usuario actual desde la BD para comparar contraseñas
            var actual = await _repositorio.ObtenerPorIdAsync(usuario.IdUsuario);
            if (actual == null)
                throw new InvalidOperationException("El usuario no existe en la base de datos.");

            // Si hay nueva contraseña, validar que no sea igual a la anterior
            if (!string.IsNullOrWhiteSpace(usuario.Contrasena))
            {
                var nuevoHash = CalcularHash(usuario.Contrasena);

                // ⚠Si la nueva contraseña tiene el mismo hash que la anterior, rechazamos
                if (!string.IsNullOrEmpty(actual.ContrasenaHash) &&
                    nuevoHash.Equals(actual.ContrasenaHash, StringComparison.OrdinalIgnoreCase))
                {
                    throw new ArgumentException("La nueva contraseña no puede ser igual a la anterior.");
                }

                usuario.ContrasenaHash = nuevoHash;
                usuario.Contrasena = null;
            }
            else
            {
                // Si no cambia la contraseña, conservar la anterior
                usuario.ContrasenaHash = actual.ContrasenaHash;
            }

            Console.WriteLine($"[UsuarioServicio] Actualizando usuario: {usuario.IdUsuario} ({usuario.Correo})");
            await _repositorio.ActualizarAsync(usuario);
        }

        // Eliminar usuario
        public async Task EliminarAsync(int id)
        {
            var entidad = await _repositorio.ObtenerPorIdAsync(id);
            if (entidad != null)
            {
                Console.WriteLine($"[UsuarioServicio] Eliminando usuario: {entidad.Correo}");
                await _repositorio.EliminarAsync(entidad);
            }
        }

        // Autenticación de usuario (login)
        public async Task<Usuario?> AutenticarAsync(string correo, string contrasena)
        {
            if (string.IsNullOrWhiteSpace(correo) || string.IsNullOrWhiteSpace(contrasena))
                return null;

            var usuario = await _repositorio.ObtenerPorCorreoAsync(correo);
            if (usuario == null)
                return null;

            string hashIngresado = CalcularHash(contrasena);

            if (usuario.ContrasenaHash == hashIngresado)
            {
                Console.WriteLine($"[Login] Usuario autenticado correctamente: {usuario.Correo}");
                return usuario;
            }

            Console.WriteLine($"[Login] Contraseña incorrecta para: {correo}");
            return null;
        }

        // Hash seguro SHA256
        private string CalcularHash(string input)
        {
            using (var sha256 = SHA256.Create())
            {
                var bytes = Encoding.UTF8.GetBytes(input);
                var hashBytes = sha256.ComputeHash(bytes);
                return BitConverter.ToString(hashBytes).Replace("-", "").ToLower();
            }
        }

        public bool VerificarContrasena(string hashAlmacenado, string contrasenaIngresada)
        {
            if (string.IsNullOrWhiteSpace(hashAlmacenado) || string.IsNullOrWhiteSpace(contrasenaIngresada))
                return false;

            string hashIngresado = CalcularHash(contrasenaIngresada);
            return hashIngresado.Equals(hashAlmacenado, StringComparison.OrdinalIgnoreCase);
        }
    }
}
