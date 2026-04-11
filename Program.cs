var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Hello Jenkin Auto222 Deploy!");

app.Run();
