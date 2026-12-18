namespace Pos.Infrastructure.Common;
public sealed record OutboxMessage(Guid Id, string Type, string Payload, DateTimeOffset OccurredAt, int Attempts = 0);
public interface IOutbox { ValueTask EnqueueAsync(OutboxMessage message, CancellationToken cancellationToken = default); IReadOnlyCollection<OutboxMessage> Pending { get; } }
public sealed class InMemoryOutbox : IOutbox {
  private readonly List<OutboxMessage> messages = [];
  public IReadOnlyCollection<OutboxMessage> Pending => messages.AsReadOnly();
  public ValueTask EnqueueAsync(OutboxMessage message, CancellationToken cancellationToken = default) { messages.Add(message); return ValueTask.CompletedTask; }
}
