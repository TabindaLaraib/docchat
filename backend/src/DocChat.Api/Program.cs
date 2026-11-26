using DocChat.Api.Ai;
using DocChat.Api.Chat;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddOpenApi();
builder.Services.AddAiServices(builder.Configuration);

var app = builder.Build();

if (app.Environment.IsDevelopment())
    app.MapOpenApi();

app.MapGet("/api/health", () => Results.Ok(new { status = "ok", time = DateTimeOffset.UtcNow }));
app.MapChatEndpoints();

app.Run();

// Lets the test project start the API in memory.
public partial class Program;