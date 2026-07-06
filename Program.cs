using Operadores.Repositories;
using Operadores.Services;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

Log.Logger = new LoggerConfiguration()
  .WriteTo.Console()
  .WriteTo.File("logs/log-.txt",
    rollingInterval: RollingInterval.Day,
    rollOnFileSizeLimit: true
  )
  .CreateLogger();

builder.Host.UseSerilog();


builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddOpenApi();

builder.Services.AddScoped<IOperadoresRepository, OperadoresOracleRepository>();
builder.Services.AddScoped<IOperatorServidce, OperadoresService>();

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();


var app = builder.Build();


if (app.Environment.IsDevelopment())
{
  app.MapOpenApi();
  app.UseSwaggerUi(options =>
  {
    options.DocumentPath = "/openapi/v1.json";
  });
}


app.UseHttpsRedirection();
app.UseAuthorization();

app.UseExceptionHandler();
app.MapControllers();

try
{
  app.Run();
}
finally
{
  Log.CloseAndFlush();
}