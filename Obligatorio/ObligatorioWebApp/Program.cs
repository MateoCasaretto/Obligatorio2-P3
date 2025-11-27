using AccessDataLogic.EntityFramework;
using AccessDataLogic.EntityFramework.Repositorys;
using Microsoft.EntityFrameworkCore;
using Obligatorio.LogicaAplicacion.CasoDeUso.GastoCU;
using Obligatorio.LogicaAplicacion.CasoDeUso.PagoCU;
using Obligatorio.LogicaAplicacion.CasoDeUso.RegistroCU;
using Obligatorio.LogicaAplicacion.CasoDeUso.UsuarioCU;
using Obligatorio.LogicaAplicacion.InterfacesCU.GastoCU;
using Obligatorio.LogicaAplicacion.InterfacesCU.PagoCu;
using Obligatorio.LogicaAplicacion.InterfacesCU.RegistroCU;
using Obligatorio.LogicaAplicacion.InterfacesCU.UsuarioCU;
using Obligatorio.RepositoryInterfaces;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddSession();

//ACA HACER LA CONEXION CON LA BASE DE DATOS SI USAMOS LA CONEXION CON EL APPSETINGS.JSON
//NO ME BORRES ESTO< ES PARA QUE YO LO PUEDA CORRER CON DOCKERS
//builder.Services.AddDbContext<ObligatorioContext>(options => options.UseSqlServer("Server=10.211.55.2,14033;Database=ObligatorioDb;User Id=sa;Password=Password1;TrustServerCertificate=True;")); /*Agreado por Juan Manuel para conectarme a Docker*/
builder.Services.AddDbContext<ObligatorioContext>(
               options => options.UseSqlServer(builder.Configuration.GetConnectionString("ObligatorioDb"))
               );

//Singleton de repositorios
builder.Services.AddScoped<IGastosRepository, RepositorioGasto>();
builder.Services.AddScoped<IUserRepository, RepositorioUsuario>();
builder.Services.AddScoped<IRegistroRepository, RepositorioRegistro>();
builder.Services.AddScoped<IPagoRepository, RepositorioPago>();

//Singleton de CUGastos
builder.Services.AddScoped<IVerTodosLosGastos, VerTodosLosGastosCU>();
builder.Services.AddScoped<IAltaGasto, AltaGastoCU>();
builder.Services.AddScoped<IObtenerGastoPorId, ObtenerGastoPorIdCU>();
builder.Services.AddScoped<IEliminarGasto, EliminarGasto>();
builder.Services.AddScoped<IEditarGasto,  EditarGastoCU>();


//Singleton de CURegistro
builder.Services.AddScoped<IAltaRegistroCU, AltaRegistroCU>();

//Singleton de CUUsuarios
builder.Services.AddScoped<ILoginUsuario, LoginUsuarioCU>();
builder.Services.AddScoped<IAaltaUsuario, AltaUsuarioCU>();

//Singleton de CUPagos
builder.Services.AddScoped<IAddUnico, AltaUnico>();
builder.Services.AddScoped<IAddRecurrente, AltaRecurrente>();
builder.Services.AddScoped<IVerTodosLosPagos, VerTodosLosPagosCU>();
builder.Services.AddScoped<IObtenerPagosEntreFechas, ObtenerPagosEntreFechasCU>();
builder.Services.AddScoped<IObtenerUsuariosPorMontoDado, ObtenerUsuariosPorMontoDadoCU>();
builder.Services.AddScoped<IObtenerPagoPorId, ObtenerPagoPorId>();



var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();
app.UseSession();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Usuario}/{action=Login}/{id?}");

app.Run();
