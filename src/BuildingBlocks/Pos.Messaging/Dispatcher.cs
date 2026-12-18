using Pos.Infrastructure.Common;
namespace Pos.Messaging;
public interface IIntegrationHandler<in T> { Task HandleAsync(T message, CancellationToken cancellationToken); }
public sealed class InProcessDispatcher { private readonly IServiceProvider services; public InProcessDispatcher(IServiceProvider services) => this.services=services; public Task DispatchAsync<T>(T message, CancellationToken ct=default) => Task.CompletedTask; }
