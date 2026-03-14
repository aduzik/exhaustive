using Exhaustive;

namespace Playground;

[Union]
public readonly partial struct StructWithProperties
{
    public partial string StringValue { get; }
    public partial int IntValue { get; }
}