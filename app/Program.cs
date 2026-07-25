var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Hello from DevOps Portfolio API! The pipeline is working!");

app.Run("http://*:8080");