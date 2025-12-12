using ReservaCancha.AccesoDatos.Contexto;
using ReservaCancha.AccesoDatos.Repositorios;
using ReservaCancha.Entidades.Core;

namespace ReservaCancha.AccesoDatos.UnidadDeTrabajo
{
    public class UnidadDeTrabajo : IDisposable
    {
        private readonly ReservaCanchaContext _context;

        // Repositorios específicos
        public UsuarioRepositorio UsuariosRepo { get; }
        public RolRepositorio RolesRepo { get; }
        public ReservaRepositorio ReservasRepo { get; }
        public PagoRepositorio PagosRepo { get; }
        public CanchaRepositorio CanchasRepo { get; }
        public HorarioRepositorio HorariosRepo { get; }
        public HistorialReservaRepositorio HistorialRepo { get; }
        public NotificacionRepositorio NotificacionesRepo { get; }
        public EstadoReservaRepositorio EstadosReservaRepo { get; }
        public FacultadRepositorio FacultadesRepo { get; }
        public AlumnosDbRepositorio AlumnosRepo { get; }

        public UnidadDeTrabajo(ReservaCanchaContext context)
        {
            _context = context;

            UsuariosRepo = new UsuarioRepositorio(_context);
            RolesRepo = new RolRepositorio(_context);
            ReservasRepo = new ReservaRepositorio(_context);
            PagosRepo = new PagoRepositorio(_context);
            CanchasRepo = new CanchaRepositorio(_context);
            HorariosRepo = new HorarioRepositorio(_context);
            HistorialRepo = new HistorialReservaRepositorio(_context);
            NotificacionesRepo = new NotificacionRepositorio(_context);
            EstadosReservaRepo = new EstadoReservaRepositorio(_context);
            FacultadesRepo = new FacultadRepositorio(_context);
            AlumnosRepo = new AlumnosDbRepositorio(_context);
        }

        public async Task GuardarAsync()
        {
            await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
