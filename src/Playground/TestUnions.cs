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

public delegate void PetSwitchDelegate<in TState>(TState state, ref Pet.SwitchExpression switchExpression);

public readonly partial struct Pet
{
    public void Switch<TState>(TState state, PetSwitchDelegate<TState> switchExpression)
    {
        var switcher = new SwitchExpression(this);
        switchExpression.Invoke(state, ref switcher);
    }

    public ref struct SwitchExpression
    {
        private readonly Pet _pet;
        private bool _hasMatch;

        public SwitchExpression(Pet pet)
        {
            _pet = pet;
            _hasMatch = false;
        }

        public void Dog(Action<Dog> handler)
        {
            if (_hasMatch || _pet.Kind != PetKind.Dog)
            {
                return;
            }

            _hasMatch = true;
            handler(_pet.Dog);
        }

        public void DogWhen(Func<Dog, bool> when, Action<Dog> handler)
        {
            if (_hasMatch || _pet.Kind != PetKind.Dog || !when(_pet.Dog))
            {
                return;
            }

            _hasMatch = true;
            handler(_pet.Dog);
        }
    }
}