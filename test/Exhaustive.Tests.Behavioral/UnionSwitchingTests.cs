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

    [Test]
    public async Task SwitcherCallsDefaultDelegateForNonMatchingCase()
    {
        Pet pet = Pet.FromDog(new Dog(Weight: 80));

        string result = "none";
        pet.Switch((ref x) =>
        {
            x.Cat(c => result = "cat");
            x.Bird(b => result = "bird");
            x.Default(() => result = "default");
        });

        await Assert.That(result).IsEqualTo("default");
    }

    [Test]
    public async Task SwitcherCallsDelegateForMatchingConditionalCase()
    {
        Pet pet = Pet.FromDog(new Dog(Weight: 80));

        string result = "none";
        pet.Switch((ref x) =>
        {
            x.DogWhen(d => d.Weight > 50, d => result = "big dog");
            x.Dog(d => result = "small dog");
        });

        await Assert.That(result).IsEqualTo("big dog");
    }

    [Test]
    public async Task SwitcherDoesNotCallDelegateForNonMatchingConditionalCase()
    {
        Pet pet = Pet.FromDog(new Dog(Weight: 80));

        string result = "none";
        pet.Switch((ref x) =>
        {
            x.DogWhen(d => d.Weight <= 50, d => result = "small dog");
            x.Dog(d => result = "big dog");
        });

        await Assert.That(result).IsEqualTo("big dog");
    }

    [Test]
    public async Task SwitcherFallsThroughWhenNoCaseMatches()
    {
        Pet pet = Pet.FromDog(new Dog(Weight: 80));

        string result = "none";
        pet.Switch((ref x) =>
        {
            x.DogWhen(d => d.Weight < 50, d => result = "small dog");
            x.Cat(c => result = "cat");
            x.Bird(b => result = "bird");
        });

        await Assert.That(result).IsEqualTo("none");
    }
}