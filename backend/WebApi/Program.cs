var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configurar CORS para permitir peticiones desde la app móvil Flutter
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFlutterApp",
        policy =>
        {
            policy.WithOrigins("*") // En producción, especifica los orígenes permitidos
                  .AllowAnyMethod()
                  .AllowAnyHeader();
        });
});

// Registrar el servicio FechaService
builder.Services.AddScoped<Servicio.Conversiones.FechaService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Usar CORS antes de otros middlewares
app.UseCors("AllowFlutterApp");

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

