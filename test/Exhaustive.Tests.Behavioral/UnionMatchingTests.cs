using Playground;

namespace Exhaustive.Tests.Behavioral;

public class UnionMatchingTests
{
    [Test]
    public async Task DogCallbackCalledForDogUnionMatchCase()
    {
        Pet pet = Pet.FromDog(new Dog());

        var result = pet.Match(
            dog => "dog",
            cat => "cat",
            bird => "bird");

        await Assert.That(result).IsEqualTo("dog");
    }

    [Test]
    public async Task DogCallbackCalledForDogUnionSwitchCase()
    {
        Pet pet = Pet.FromDog(new Dog());

        string result = string.Empty;
        pet.Switch(
            dog => result = "dog",
            cat => result = "cat",
            bird => result = "bird");

        await Assert.That(result).IsEqualTo("dog");
    }
}