using Exhaustive;

namespace Playground;

public record Dog(int Weight)
{
    public string Bark() => "Woof!";
}

public record Cat
{
    public string Meow() => "Meow";
}

public record Bird
{
    public string Tweet() => "Tweet";
}

[Union]
public readonly partial struct Pet
{
    public partial Dog Dog { get; }
    public partial Cat Cat { get; }
    public partial Bird Bird { get; }
}