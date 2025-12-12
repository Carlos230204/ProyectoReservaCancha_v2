using ReservaCancha.AccesoDatos.Interfaces;
using ReservaCancha.Entidades.Core;
using ReservaCancha.LogicaNegocio.Interfaces;

namespace ReservaCancha.LogicaNegocio.Servicios
{
    public class PagoServicio : IPagoServicio
    {
        private readonly IPagoRepositorio _repositorio;

        public PagoServicio(IPagoRepositorio repositorio)
        {
            _repositorio = repositorio;
        }

        public async Task<Pago?> ObtenerPorIdAsync(int id)
        {
            return await _repositorio.ObtenerPorIdAsync(id);
        }

        public async Task RegistrarAsync(Pago pago) =>
            await _repositorio.AgregarAsync(pago);

        public async Task VerificarAsync(int idPago, int idAdmin, bool aprobado)
        {
            var pago = await _repositorio.ObtenerPorIdAsync(idPago);
            if (pago != null)
            {
                pago.EstadoPago = aprobado ? "Aprobado" : "Rechazado";
                await _repositorio.ActualizarAsync(pago);
            }
        }

        public async Task<Pago?> ObtenerPorReservaIdAsync(int idReserva)
        {
            var pagos = await _repositorio.ObtenerTodosAsync();
            return pagos.FirstOrDefault(p => p.IdReserva == idReserva);
        }
    }
}
