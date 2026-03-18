using Playground;

namespace Exhaustive.Tests.Behavioral;

public class FactoryTests
{
    [Test]
    public async Task UninitializedPetsHaveUndefinedKind()
    {
        Pet undefined = default;

        await Assert.That(undefined.Kind).IsEqualTo(PetKind.Undefined);
    }

    [Test]
    public async Task FactoryConstructsUnionWithCorrectKind()
    {
        var dog = Pet.FromDog(new Dog());

        await Assert.That(dog.Kind).IsEqualTo(PetKind.Dog);
    }
}