using ReservaCancha.Entidades.Core;

namespace ReservaCancha.LogicaNegocio.Interfaces
{
    public interface IUsuarioServicio
    {
        Task<IEnumerable<Usuario>> ObtenerTodosAsync();
        Task<Usuario?> ObtenerPorIdAsync(int id);
        Task CrearAsync(Usuario usuario);
        Task ActualizarAsync(Usuario usuario);
        Task EliminarAsync(int id);
        Task<Usuario?> AutenticarAsync(string correo, string contrasena);
        bool VerificarContrasena(string hashAlmacenado, string contrasenaIngresada);
    }
}