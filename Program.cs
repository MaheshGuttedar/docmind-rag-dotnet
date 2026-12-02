var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

// Placeholder: replace with real retrieval + LLM streaming (milestones 2 and 3).
app.MapGet("/ask", async (string q, HttpContext ctx) =>
{
    ctx.Response.ContentType = "text/event-stream";
    foreach (var word in $"TODO: answer for '{q}'".Split(' '))
    {
        await ctx.Response.WriteAsync($"data: {word}\n\n");
        await ctx.Response.Body.FlushAsync();
        await Task.Delay(100);
    }
});

app.Run();
