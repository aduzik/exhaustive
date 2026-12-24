namespace Exhaustive.Tests;

public class TestSyntax
{
    public const string ResultType =
        """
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
        """;
}