var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () =>
{
    var message = "Hello from the dev container!";
    return Results.Ok(new { message });
});

app.Run();
