using Pos.Infrastructure.Common;
using Pos.SharedKernel;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<IOutbox, InMemoryOutbox>();
builder.Services.AddHealthChecks();
var app = builder.Build();
app.MapGet("/health", () => Results.Ok(new { status="healthy", service="nextgen-pos", timestamp=DateTimeOffset.UtcNow }));
app.MapGet("/api/v1/finance/money/{amount:decimal}", (decimal amount) => Results.Ok(new Money(amount).Round()));
app.MapPost("/api/v1/outbox", async (OutboxMessage message, IOutbox outbox, CancellationToken ct) => { await outbox.EnqueueAsync(message with { Id = Guid.CreateVersion7(), OccurredAt = DateTimeOffset.UtcNow }, ct); return Results.Accepted(value: message); });
app.MapGet("/api/v1/outbox", (IOutbox outbox) => Results.Ok(outbox.Pending));
app.MapHealthChecks("/health/ready");
app.Run();
public partial class Program { }
