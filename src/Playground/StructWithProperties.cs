using Exhaustive;

namespace Playground;

[Union]
public readonly partial struct StructWithProperties
{
    public partial string StringValue { get; }
    public partial int IntValue { get; }

    public static string X(StructWithProperties p)
    {
        return p.Match(
            stringValueFunc: value => value,
            intValueFunc: value => value.ToString());
    }
}