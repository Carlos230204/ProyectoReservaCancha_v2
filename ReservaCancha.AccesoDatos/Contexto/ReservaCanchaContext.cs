using Microsoft.EntityFrameworkCore;
using ReservaCancha.Entidades.Core;

namespace ReservaCancha.AccesoDatos.Contexto
{
    public class ReservaCanchaContext : DbContext
    {
        public ReservaCanchaContext(DbContextOptions<ReservaCanchaContext> options)
            : base(options)
        {
        }

        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Rol> Roles { get; set; }
        public DbSet<Reserva> Reservas { get; set; }
        public DbSet<Pago> Pagos { get; set; }
        public DbSet<Cancha> Canchas { get; set; }
        public DbSet<Horario> Horarios { get; set; }
        public DbSet<HistorialReserva> HistorialReservas { get; set; }
        public DbSet<Notificacion> Notificaciones { get; set; }
        public DbSet<EstadoReserva> EstadosReserva { get; set; }
        public DbSet<Facultad> Facultades { get; set; }
        public DbSet<AlumnosDb> Alumnos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Usuario
            modelBuilder.Entity<Usuario>(entity =>
            {
                entity.ToTable("usuario");
                entity.HasKey(u => u.IdUsuario);
                entity.Property(u => u.IdUsuario).HasColumnName("id_usuario");
                entity.Property(u => u.IdRol).HasColumnName("id_rol");
                entity.Property(u => u.Codigo).HasColumnName("codigo");
                entity.Property(u => u.Nombre).HasColumnName("nombre");
                entity.Property(u => u.Apellidos).HasColumnName("apellidos");
                entity.Property(u => u.Correo).HasColumnName("correo");
                entity.Property(u => u.ContrasenaHash).HasColumnName("contrasena_hash");
                entity.Property(u => u.Activo).HasColumnName("activo");
                entity.Property(u => u.FechaRegistro).HasColumnName("fecha_registro");

                entity.HasOne(u => u.Rol)
                      .WithMany(r => r.Usuarios)
                      .HasForeignKey(u => u.IdRol)
                      .HasConstraintName("usuario_id_rol_fkey");
            });

            // Rol
            modelBuilder.Entity<Rol>(entity =>
            {
                entity.ToTable("rol");
                entity.HasKey(r => r.IdRol);
                entity.Property(r => r.IdRol).HasColumnName("id_rol");
                entity.Property(r => r.Descripcion).HasColumnName("descripcion");
            });

            // Reserva
            modelBuilder.Entity<Reserva>(entity =>
            {
                entity.ToTable("reserva");
                entity.HasKey(r => r.IdReserva);
                entity.Property(r => r.IdReserva).HasColumnName("id_reserva");
                entity.Property(r => r.IdUsuario).HasColumnName("id_usuario");
                entity.Property(r => r.IdEstadoR).HasColumnName("id_estador");
                entity.Property(r => r.IdHorario).HasColumnName("id_horario");
                entity.Property(r => r.Fecha).HasColumnName("fecha");
                entity.Property(r => r.HoraInicio).HasColumnName("hora_inicio");
                entity.Property(r => r.HoraFin).HasColumnName("hora_fin");
                entity.Property(r => r.EsCampeonato).HasColumnName("es_campeonato");
                entity.Property(r => r.CreadoEn).HasColumnName("creado_en");
                entity.Property(r => r.EsDePago).HasColumnName("EsDePago");

                entity.HasOne(r => r.Usuario)
                      .WithMany(u => u.Reservas)
                      .HasForeignKey(r => r.IdUsuario);

                entity.HasOne(r => r.EstadoReserva)
                      .WithMany(e => e.Reservas)
                      .HasForeignKey(r => r.IdEstadoR);

                entity.HasOne(r => r.Horario)
                      .WithOne(h => h.Reserva)
                      .HasForeignKey<Reserva>(r => r.IdHorario);
            });

            // Pago
            modelBuilder.Entity<Pago>(entity =>
            {
                entity.ToTable("pago");
                entity.HasKey(p => p.IdPago);
                entity.Property(p => p.IdPago).HasColumnName("id_pago");
                entity.Property(p => p.IdReserva).HasColumnName("id_reserva");
                entity.Property(p => p.ComprobantePdf).HasColumnName("comprobante_pdf");
                entity.Property(p => p.EstadoPago).HasColumnName("estado_pago")
                      .HasConversion<string>();
                entity.Property(p => p.Monto).HasColumnName("monto");
                entity.Property(p => p.FechaPago).HasColumnName("fecha_pago");

                entity.HasOne(p => p.Reserva)
                      .WithOne(r => r.Pago)
                      .HasForeignKey<Pago>(p => p.IdReserva);
            });

            // Cancha
            modelBuilder.Entity<Cancha>(entity =>
            {
                entity.ToTable("cancha");
                entity.HasKey(c => c.IdCancha);
                entity.Property(c => c.IdCancha).HasColumnName("id_cancha");
                entity.Property(c => c.Nombre).HasColumnName("nombre");
                entity.Property(c => c.Ubicacion).HasColumnName("ubicacion");
                entity.Property(c => c.Capacidad).HasColumnName("capacidad");
                entity.Property(c => c.TipoSuperficie).HasColumnName("tipo_superficie");
                entity.Property(c => c.Estado).HasColumnName("estado");
                entity.Property(c => c.FechaCreacion).HasColumnName("fecha_creacion");
            });

            // Horario
            modelBuilder.Entity<Horario>(entity =>
            {
                entity.ToTable("horario");
                entity.HasKey(h => h.IdHorario);
                entity.Property(h => h.IdHorario).HasColumnName("id_horario");
                entity.Property(h => h.IdCancha).HasColumnName("id_cancha");
                entity.Property(h => h.Fecha).HasColumnName("fecha");
                entity.Property(h => h.HoraInicio).HasColumnName("hora_inicio");
                entity.Property(h => h.HoraFin).HasColumnName("hora_fin");
                entity.Property(h => h.Disponible).HasColumnName("disponible");

                entity.HasOne(h => h.Cancha)
                      .WithMany(c => c.Horarios)
                      .HasForeignKey(h => h.IdCancha);
            });

            // HistorialReserva
            modelBuilder.Entity<HistorialReserva>(entity =>
            {
                entity.ToTable("historialreserva");
                entity.HasKey(h => h.IdHistorial);
                entity.Property(h => h.IdHistorial).HasColumnName("id_historial");
                entity.Property(h => h.IdReserva).HasColumnName("id_reserva");
                entity.Property(h => h.IdUsuario).HasColumnName("id_usuario");
                entity.Property(h => h.Accion).HasColumnName("accion");
                entity.Property(h => h.Detalle).HasColumnName("detalle");
                entity.Property(h => h.Fecha).HasColumnName("fecha");

                entity.HasOne(h => h.Reserva)
                      .WithMany(r => r.Historial)
                      .HasForeignKey(h => h.IdReserva);

                entity.HasOne(h => h.Usuario)
                      .WithMany(u => u.HistorialAcciones)
                      .HasForeignKey(h => h.IdUsuario);
            });

            // Notificacion
            modelBuilder.Entity<Notificacion>(entity =>
            {
                entity.ToTable("notificacion");
                entity.HasKey(n => n.IdNotificacion);
                entity.Property(n => n.IdNotificacion).HasColumnName("id_notificacion");
                entity.Property(n => n.IdUsuario).HasColumnName("id_usuario");
                entity.Property(n => n.IdReserva).HasColumnName("id_reserva");
                entity.Property(n => n.Mensaje).HasColumnName("mensaje");
                entity.Property(n => n.Tipo).HasColumnName("tipo");
                entity.Property(n => n.Enviado).HasColumnName("enviado");
                entity.Property(n => n.Fecha).HasColumnName("fecha");

                entity.HasOne(n => n.Usuario)
                      .WithMany(u => u.Notificaciones)
                      .HasForeignKey(n => n.IdUsuario);

                entity.HasOne(n => n.Reserva)
                      .WithMany(r => r.Notificaciones)
                      .HasForeignKey(n => n.IdReserva);
            });

            // EstadoReserva
            modelBuilder.Entity<EstadoReserva>(entity =>
            {
                entity.ToTable("estadoreserva");
                entity.HasKey(e => e.IdEstadoR);
                entity.Property(e => e.IdEstadoR).HasColumnName("id_estador");
                entity.Property(e => e.NombreEstado).HasColumnName("nombreestado");
            });

            // Facultad
            modelBuilder.Entity<Facultad>(entity =>
            {
                entity.ToTable("facultad");
                entity.HasKey(f => f.IdFacultad);
                entity.Property(f => f.IdFacultad).HasColumnName("id_facultad");
                entity.Property(f => f.Nombre).HasColumnName("facultad");
            });

            // AlumnosDb
            modelBuilder.Entity<AlumnosDb>(entity =>
            {
                entity.ToTable("alumnosdb");
                entity.HasKey(a => a.IdAlumno);
                entity.Property(a => a.IdAlumno).HasColumnName("id_alumno");
                entity.Property(a => a.IdFacultad).HasColumnName("id_facultad");
                entity.Property(a => a.NombreCompleto).HasColumnName("nombre_completo");
                entity.Property(a => a.CorreoInstitucional).HasColumnName("correo_institucional");
                entity.Property(a => a.CodigoAlumno).HasColumnName("codigo_alumno");
                entity.Property(a => a.TipoDocumento).HasColumnName("tipo_documento");
                entity.Property(a => a.NumeroDocumento).HasColumnName("numero_documento");

                entity.HasOne(a => a.Facultad)
                      .WithMany(f => f.Alumnos)
                      .HasForeignKey(a => a.IdFacultad);
            });
        }
    }
}
