using Peliculas.Core.Interfaces;
using Peliculas.Core.Repository.Interfaces;
using Peliculas.ReglasDeNegocio.Reglas;
/*using Peliculas.Repositorios.Sql;     Para SQL Server*/
using Peliculas.Repositorios.MongoDb.Repositorios;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddScoped<IPeliculaReglasDeNegocio, PeliculaRdn>();
builder.Services.AddScoped<IPeliculaRepositorio, PeliculaRepositorio>();


builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
//{
    app.UseSwagger();
    app.UseSwaggerUI();
//}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
