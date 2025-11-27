using AccessDataLogic.EntityFramework;
using AccessDataLogic.EntityFramework.Repositorys;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Obligatorio.LogicaAplicacion.CasoDeUso.EquipoCU;
using Obligatorio.LogicaAplicacion.CasoDeUso.GastoCU;
using Obligatorio.LogicaAplicacion.CasoDeUso.PagoCU;
using Obligatorio.LogicaAplicacion.CasoDeUso.RegistroCU;
using Obligatorio.LogicaAplicacion.CasoDeUso.UsuarioCU;
using Obligatorio.LogicaAplicacion.InterfacesCU.EquipoCU;
using Obligatorio.LogicaAplicacion.InterfacesCU.GastoCU;
using Obligatorio.LogicaAplicacion.InterfacesCU.PagoCu;
using Obligatorio.LogicaAplicacion.InterfacesCU.RegistroCU;
using Obligatorio.LogicaAplicacion.InterfacesCU.UsuarioCU;
using Obligatorio.RepositoryInterfaces;
using Swashbuckle.AspNetCore.Filters;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle

//------------------------------------ACA VA JWT------------------------------------
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
.AddJwtBearer(aut =>
{
    aut.RequireHttpsMetadata = false;
    aut.SaveToken = true;
    aut.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(builder.Configuration.GetSection("SecretTokenKey").Value!)),
        ValidateIssuer = false,
        ValidateAudience = false
    };
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(opciones =>
{
    opciones.AddSecurityDefinition("oauth2", new OpenApiSecurityScheme()
    {
        Description = "Autorización estándar mediante esquema Bearer",
        In = ParameterLocation.Header,
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey
    });

    opciones.OperationFilter<SecurityRequirementsOperationFilter>();

    opciones.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Documentación de obligatorio Aguiar y Casaretto",
        Description = "Endpoints del obligatorio",
        Contact = new OpenApiContact
        {
            Email = "m.casaretto52@gmail.com"
        },
        Version = "v1"
    });
});

builder.Services.AddDbContext<ObligatorioContext>(
               options => options.UseSqlServer(
                   builder.Configuration.GetConnectionString("ObligatorioDb")
                   )
               );

//Singleton de repositorios
builder.Services.AddScoped<IPagoRepository, RepositorioPago>();
builder.Services.AddScoped<IUserRepository, RepositorioUsuario>();
builder.Services.AddScoped<IEquipoRepository, EquipoRepositorio>();
builder.Services.AddScoped<IRegistroRepository, RepositorioRegistro>();
builder.Services.AddScoped<IGastosRepository, RepositorioGasto>();

//Singleton de CUPagos
builder.Services.AddScoped<IObtenerPagoPorId, ObtenerPagoPorId>();
builder.Services.AddScoped<IAddUnico, AltaUnico>();
builder.Services.AddScoped<IAddRecurrente, AltaRecurrente>();
builder.Services.AddScoped<IObtenerPagosPorUsuario, ObtenerPagosPorUsuarioCU>();

//Singleton de CUUsuario
builder.Services.AddScoped<ILoginUsuario, LoginUsuarioCU>();
builder.Services.AddScoped<IUpdateContrasena, UpdateContrasena>();
builder.Services.AddScoped<IVerTodosLosUsuarios, VerTodosLosUsuariosCU>();

//Singleton de CUEquipo
builder.Services.AddScoped<IBuscarEquipoPorMonto, ObtenerEquiposPorMonto>();

//Singleton de CURegistro
builder.Services.AddScoped<IObtenerRegistrosPorGasto, ObtenerRegistrosPorGastos>();

//Singleton de CUGasto
builder.Services.AddScoped<IVerTodosLosGastos, VerTodosLosGastosCU>();


var app = builder.Build();


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
