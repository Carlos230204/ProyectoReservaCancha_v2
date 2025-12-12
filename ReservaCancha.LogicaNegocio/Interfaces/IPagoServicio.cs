using ReservaCancha.Entidades.Core;

namespace ReservaCancha.LogicaNegocio.Interfaces
{
    public interface IPagoServicio
    {
        Task<Pago?> ObtenerPorIdAsync(int id);
        Task RegistrarAsync(Pago pago);
        Task VerificarAsync(int idPago, int idAdmin, bool aprobado);
        Task<Pago?> ObtenerPorReservaIdAsync(int idReserva);
    }
}