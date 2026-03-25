using Playground;

namespace Exhaustive.Tests.Behavioral;

public class UnionSwitchingTests
{
    [Test]
    public async Task SwitcherCallsDelegateForMatchingCase()
    {
        Pet pet = Pet.FromDog(new Dog(Weight: 80));

        string result = "none";
        pet.Switch((ref x) =>
        {
            x.Dog(dog => result = "dog");
            x.Default(() => result = "default");
        });

        await Assert.That(result).IsEqualTo("dog");
    }
}