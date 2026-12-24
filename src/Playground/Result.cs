using Exhaustive;

namespace Playground;

public interface IError;

public readonly record struct Success;

[Union]
public readonly partial struct Result<TError> where TError : IError
{
    public partial Success Success { get; }
    public partial TError Error { get; }
}

public abstract record TestError : IError
{
    public record BadVibesError : TestError;

    public record HauntedError : TestError;
}