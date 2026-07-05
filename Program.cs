using UnitConverter.Extensions;
using UnitConverter.Factory;
using UnitConverter.Services.Implementations;
using UnitConverter.Services.Interfaces;
using UnitConverter.Strategies.Implementations;
using UnitConverter.Strategies.Interfaces;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<IConversionService, ConversionService>();

builder.Services.AddScoped<IUnitConverter, LengthConverter>();
builder.Services.AddScoped<IUnitConverter, WeightConverter>();
builder.Services.AddScoped<IUnitConverter, TemperatureConverter>();

builder.Services.AddScoped<ConverterFactory>();

var app = builder.Build();

app.UseGlobalExceptionMiddleware();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();