using Microsoft.EntityFrameworkCore;
using ReservaCancha.AccesoDatos.Interfaces;
using ReservaCancha.Entidades.Core;
using ReservaCancha.LogicaNegocio.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ReservaCancha.LogicaNegocio.Servicios
{
    public class ReservaServicio : IReservaServicio
    {
        private readonly IReservaRepositorio _reservaRepositorio;
        private readonly IEstadoReservaRepositorio _estadoRepo;

        public ReservaServicio(IReservaRepositorio reservaRepositorio, IEstadoReservaRepositorio estadoRepo)
        {
            _reservaRepositorio = reservaRepositorio;
            _estadoRepo = estadoRepo;
        }

        public async Task<IEnumerable<Reserva>> ObtenerTodasAsync()
        {
            return await _reservaRepositorio.ObtenerReservasConDetallesAsync();
        }

        public async Task<Reserva?> ObtenerPorIdAsync(int id) =>
            await _reservaRepositorio.ObtenerPorIdAsync(id);

        public async Task CrearAsync(Reserva reserva) =>
            await _reservaRepositorio.AgregarAsync(reserva);

        public async Task ActualizarAsync(Reserva reserva) =>
            await _reservaRepositorio.ActualizarAsync(reserva);

        public async Task CancelarAsync(int idReserva)
        {
            var reserva = await _reservaRepositorio.ObtenerPorIdAsync(idReserva);
            if (reserva != null)
            {
                var estado = (await _estadoRepo.BuscarAsync(e => e.NombreEstado.ToLower() == "cancelado")).FirstOrDefault();
                reserva.IdEstadoR = estado?.IdEstadoR ?? 3;
                await _reservaRepositorio.ActualizarAsync(reserva);
            }
        }

        public async Task<IEnumerable<Reserva>> ObtenerPorRangoAsync(DateTime? fechaInicio, DateTime? fechaFin)
        {
            var todas = await _reservaRepositorio.ObtenerReservasConDetallesAsync();

            return todas.Where(r =>
                (!fechaInicio.HasValue || r.Fecha.ToDateTime(r.HoraInicio) >= fechaInicio.Value) &&
                (!fechaFin.HasValue || r.Fecha.ToDateTime(r.HoraFin) <= fechaFin.Value)
            );
        }

        public async Task<IEnumerable<Reserva>> ObtenerReservasPagadasAsync()
        {
            var todas = await _reservaRepositorio.ObtenerReservasConDetallesAsync();
            return todas.Where(r => r.EsDePago);
        }

        public async Task<IEnumerable<Reserva>> ObtenerReservasGratuitasAsync()
        {
            var todas = await _reservaRepositorio.ObtenerReservasConDetallesAsync();
            return todas.Where(r => !r.EsDePago);
        }

        public async Task CambiarEstadoAsync(int idReserva, int nuevoEstado)
        {
            var reserva = await _reservaRepositorio.ObtenerPorIdAsync(idReserva);
            if (reserva == null)
                throw new Exception("Reserva no encontrada.");

            reserva.IdEstadoR = nuevoEstado;

            if (reserva.CreadoEn.Kind == DateTimeKind.Unspecified)
                reserva.CreadoEn = DateTime.SpecifyKind(reserva.CreadoEn, DateTimeKind.Utc);

            await _reservaRepositorio.ActualizarAsync(reserva);
        }
        public async Task EliminarAsync(int idReserva)
        {
            var reserva = await _reservaRepositorio.ObtenerPorIdAsync(idReserva);
            if (reserva != null)
            {
                await _reservaRepositorio.EliminarAsync(reserva);
            }
        }

    }
}
