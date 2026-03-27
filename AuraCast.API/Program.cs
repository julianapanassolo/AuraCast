using AuraCast.Infrastructure.Persistencia;
using Microsoft.EntityFrameworkCore;
using AuraCast.Application.Interfaces;
using AuraCast.Infrastructure.Repositorios;
using AuraCast.Infrastructure.Integracao;
using AuraCast.Application.Servicos;
using AuraCast.API.Middleware;
using AuraCast.Application.Mapeamentos;

var builder = WebApplication.CreateBuilder(args);


var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AuraCastDbContext>(options =>
{

    options.UseMySQL(connectionString!);
});


builder.Services.AddControllers();
builder.Services.AddScoped<IPrevisaoRepository, PrevisaoRepository>();
builder.Services.AddHttpClient<IMeteorologiaExternaService, OpenWeatherMapService>();
builder.Services.AddScoped<IPrevisaoManager, PrevisaoManager>();
builder.Services.AddAutoMapper(config =>
{
    config.AddProfile<PrevisaoProfile>();
});


builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCors(options =>
{
    options.AddPolicy("PermitirTudo",
    politica => politica.AllowAnyOrigin()
                        .AllowAnyMethod()
                        .AllowAnyHeader());
});

var app = builder.Build();


if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.UseCors("PermitirTudo");
app.MapControllers();
app.UseMiddleware<ExceptionMiddleware>();


app.Run();