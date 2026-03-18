using Playground;

namespace Exhaustive.Tests.Behavioral;

public class UnionMatchingTests
{
    [Test]
    public async Task DogCallbackCalledForDogUnionCase()
    {
        Pet pet = Pet.FromDog(new Dog());

        var result = pet.Match(
            dog => "dog",
            cat => "cat",
            bird => "bird");

        await Assert.That(result).IsEqualTo("dog");
    }
}