var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};
//minimaum api
app.MapGet("/weatherforecast", () =>
{
    var forecast =  Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast")
.WithOpenApi();

// NOVOS ENDPOINTS - TESTES

// get simples
app.MapGet("/hello", () => "Hello World!")
    .WithName("SayHello!")
    .WithOpenApi();

// get com parametro na url
app.MapGet("/hello/{name}", (string name) => $"Hello {name}!")
    .WithName("SayHelloToName")
    .WithOpenApi();

// Endpoint GET com query parameter
app.MapGet("/users", (string? search) => 
    {
        var users = new[] { "aaa", "bbbb", "Pedro", "Ana" };
    
        if (string.IsNullOrEmpty(search))
            return users;
    
        return users.Where(u => u.Contains(search, StringComparison.OrdinalIgnoreCase)).ToArray();
    })
    .WithName("GetUsers")
    .WithOpenApi();
    

app.Run();
record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
