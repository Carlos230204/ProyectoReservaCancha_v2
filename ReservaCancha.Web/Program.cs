using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using ReservaCancha.AccesoDatos.Contexto;
using ReservaCancha.AccesoDatos.Interfaces;
using ReservaCancha.AccesoDatos.Repositorios;
using ReservaCancha.AccesoDatos.UnidadDeTrabajo;
using ReservaCancha.LogicaNegocio.Interfaces;
using ReservaCancha.LogicaNegocio.Servicios;
using QuestPDF.Infrastructure;

QuestPDF.Settings.License = LicenseType.Community;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddTransient<PdfReservaService>();
builder.Services.AddTransient<DashboardPdfService>();

// Conexión a PostgreSQL
builder.Services.AddDbContext<ReservaCanchaContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("PostgresConnection")));

// Registrar Servicio de reportes
builder.Services.AddScoped<IReportesService, ReportesService>();

// Registrar Unidad de Trabajo
builder.Services.AddScoped<UnidadDeTrabajo>();

// Registro de Repositorios
builder.Services.AddScoped<IUsuarioRepositorio, UsuarioRepositorio>();
builder.Services.AddScoped<IRolRepositorio, RolRepositorio>();
builder.Services.AddScoped<ICanchaRepositorio, CanchaRepositorio>();
builder.Services.AddScoped<IHorarioRepositorio, HorarioRepositorio>();
builder.Services.AddScoped<IReservaRepositorio, ReservaRepositorio>();
builder.Services.AddScoped<IEstadoReservaRepositorio, EstadoReservaRepositorio>();
builder.Services.AddScoped<IHistorialReservaRepositorio, HistorialReservaRepositorio>();
builder.Services.AddScoped<INotificacionRepositorio, NotificacionRepositorio>();
builder.Services.AddScoped<IPagoRepositorio, PagoRepositorio>();
builder.Services.AddScoped<IFacultadRepositorio, FacultadRepositorio>();
builder.Services.AddScoped<IAlumnosDbRepositorio, AlumnosDbRepositorio>();

// Registrar Servicios
builder.Services.AddScoped<IUsuarioServicio, UsuarioServicio>();
builder.Services.AddScoped<IRolServicio, RolServicio>();
builder.Services.AddScoped<ICanchaServicio, CanchaServicio>();
builder.Services.AddScoped<IHorarioServicio, HorarioServicio>();
builder.Services.AddScoped<IReservaServicio, ReservaServicio>();
builder.Services.AddScoped<IEstadoReservaServicio, EstadoReservaServicio>();
builder.Services.AddScoped<IHistorialReservaServicio, HistorialReservaServicio>();
builder.Services.AddScoped<INotificacionServicio, NotificacionServicio>();
builder.Services.AddScoped<IPagoServicio, PagoServicio>();
builder.Services.AddScoped<IFacultadServicio, FacultadServicio>();
builder.Services.AddScoped<IAlumnoServicio, AlumnoServicio>();

// MVC
builder.Services.AddControllersWithViews();

// Autenticación con cookies
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/Denied";
        options.LogoutPath = "/Account/Logout";
    });

// Configurar Kestrel explícitamente
builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenAnyIP(7224, listenOptions =>
    {
        listenOptions.UseHttps();
    });
});

var app = builder.Build();

// Middleware
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

// Ruta por defecto -> Login
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");

app.Run();
