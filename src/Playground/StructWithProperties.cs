using Exhaustive;

namespace Playground;

[Union]
public partial struct StructWithProperties
{
    public partial string StringValue { get; }
    public partial int IntValue { get; }
}