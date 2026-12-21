var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<AgentSession>();

var app = builder.Build();

app.MapGet("/", () => "Hello World!"); // Minimal API

app.MapGet("/api/sessions", (AgentSession session1, AgentSession session2) => Results.Ok(new SessionReponse(session1.Id, session2.Id)));

// app.MapControllers(); // MVC

app.Run();


public record SessionReponse(Guid Session1, Guid Session2);
