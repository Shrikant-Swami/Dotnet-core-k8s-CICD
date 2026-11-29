var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddHealthChecks();

var app = builder.Build();

app.MapOpenApi();
app.UseSwaggerUI(options =>
    options.SwaggerEndpoint("/openapi/v1.json", "WeatherApp v1"));

app.MapGet("/", () => "Hello from WeatherApp V2 !");

app.MapGet("/weather", () =>
{
    string[] summaries = ["Cool", "Mild", "Warm", "Hot"];

    return Enumerable.Range(1, 5).Select(day => new
    {
        Date = DateOnly.FromDateTime(DateTime.Now.AddDays(day)),
        TemperatureC = Random.Shared.Next(15, 40),
        Summary = summaries[Random.Shared.Next(summaries.Length)]
    });
});

app.MapHealthChecks("/health");

app.Run();