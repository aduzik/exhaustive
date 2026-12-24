using Exhaustive;

namespace Playground;

[Union(ImplicitConversions = false)]
public readonly partial struct Validation
{
    public partial string Ok { get; }
    public partial string Error { get; }
}