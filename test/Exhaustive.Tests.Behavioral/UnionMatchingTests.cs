using Playground;

namespace Exhaustive.Tests.Behavioral;

public class UnionMatchingTests
{
    [Test]
    public async Task MatchCallsCaseCallbackForMatchingCase()
    {
        Pet pet = Pet.FromDog(new Dog(80));

        var result = pet.Match<string>(
            static (ref x) =>
            {
                x.Dog(dog => dog.Bark());
                x.Default(() => "...eerie silence");
            });

        await Assert.That(result).IsEqualTo("Woof!");
    }

    [Test]
    public async Task MatchCallsConditionalCallbackForMatchingCase()
    {
        Pet pet = Pet.FromDog(new Dog(80));

        var result = pet.Match<string>((ref x) =>
        {
            x.DogWhen(d => d.Weight >= 50, d => "Big Dog");
            x.Dog(d => "Small Dog");
            x.Default(() => "Not a dog");
        });

        await Assert.That(result).IsEqualTo("Big Dog");
    }

    [Test]
    public async Task MatchCallsConditionalsInOrder()
    {
        Pet pet = Pet.FromDog(new Dog(80));

        var result = pet.Match<string>((ref x) =>
        {
            x.Dog(d => "Any Dog");
            x.DogWhen(d => d.Weight >= 50, d => "Big Dog");
            x.Default(() => "Not a dog");
        });

        await Assert.That(result).IsEqualTo("Any Dog");
    }

    [Test]
    public async Task MatchCallsDefaultCallbackForNonMatchingCase()
    {
        Pet pet = Pet.FromCat(new Cat());

        var result = pet.Match<string>(
            static (ref x) =>
            {
                x.Dog(dog => dog.Bark());
                x.Default(() => "...eerie silence");
            });

        await Assert.That(result).IsEqualTo("...eerie silence");
    }

    [Test]
    public async Task MatchThrowsExceptionWhenCaseIsUnhandled()
    {
        Pet pet = Pet.FromCat(new Cat());

        void Act()
        {
            pet.Match<string>(
                static (ref x) =>
                {
                    x.Dog(dog => dog.Bark());
                });
        }

        await Assert.That(Act).Throws<InvalidOperationException>();
    }

    [Test]
    public async Task MatchCallsCaseCallbackWithStateForMatchingCase()
    {
        Pet pet = Pet.FromDog(new Dog(80));

        var result = pet.Match<string>().WithState("prefix: ",
            static (state, ref x) =>
            {
                x.Dog(dog => state + dog.Bark());
                x.Default(() => "...eerie silence");
            });

        await Assert.That(result).IsEqualTo("prefix: Woof!");
    }

    [Test]
    public async Task MatchCallsDefaultCallbackWithStateForNonMatchingCase()
    {
        Pet pet = Pet.FromCat(new Cat());

        var result = pet.Match<string>().WithState("prefix: ",
            static (state, ref x) =>
            {
                x.Dog(dog => dog.Bark());
                x.Default(() => state + "...eerie silence");
            });

        await Assert.That(result).IsEqualTo("prefix: ...eerie silence");
    }

    //
    // [Test]
    // public async Task DogCallbackCalledForDogUnionSwitchCase()
    // {
    //     Pet pet = Pet.FromDog(new Dog());
    //
    //     string result = string.Empty;
    //     pet.Switch(
    //         dog => result = "dog",
    //         cat => result = "cat",
    //         bird => result = "bird");
    //
    //     await Assert.That(result).IsEqualTo("dog");
    // }
}