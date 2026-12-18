namespace Pos.SharedKernel;
public abstract class Entity { public Guid Id { get; init; } = Guid.CreateVersion7(); }
public readonly record struct Money(decimal Amount, string Currency = "LYD") {
  public Money Round() => new(decimal.Round(Amount, 3, MidpointRounding.AwayFromZero), Currency);
  public static Money operator +(Money a, Money b) => new(a.Amount + b.Amount, a.Currency);
  public static Money operator -(Money a, Money b) => new(a.Amount - b.Amount, a.Currency);
}
public readonly record struct Quantity(decimal Value) {
  public Quantity Round() => new(decimal.Round(Value, 4, MidpointRounding.AwayFromZero));
}
public sealed record Result<T>(bool IsSuccess, T? Value, string? Error) {
  public static Result<T> Ok(T value) => new(true, value, null);
  public static Result<T> Fail(string error) => new(false, default, error);
}
