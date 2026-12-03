using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(options =>
        // React envía el id como texto ("1") en el PUT; esto permite leerlo como número
        options.JsonSerializerOptions.NumberHandling = JsonNumberHandling.AllowReadingFromString);

var app = builder.Build();

app.MapControllers();

app.Run();