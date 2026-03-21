using Playground;

namespace Exhaustive.Tests.Behavioral;

public class UnionMatchingTests
{
    [Test]
    public async Task CaseCallbackCalledForMatchingCase()
    {
        Pet pet = Pet.FromDog(new Dog());

        var result = pet.Match<string>(
            static (ref x) =>
            {
                x.Dog(dog => dog.Bark());
                x.Default(() => "...eerie silence");
            });

        await Assert.That(result).IsEqualTo("Woof!");
    }

    [Test]
    public async Task DefaultCallbackCalledForNonMatchingCase()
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
    public async Task ExceptionThrownWhenCaseIsUnhandled()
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
    public async Task CaseCallbackWithStateCalledForMatchingCase()
    {
        Pet pet = Pet.FromDog(new Dog());

        var result = pet.Match<string>().WithState("prefix: ",
            static (state, ref x) =>
            {
                x.Dog(dog => state + dog.Bark());
                x.Default(() => "...eerie silence");
            });

        await Assert.That(result).IsEqualTo("prefix: Woof!");
    }

    [Test]
    public async Task DefaultCallbackWithStateCalledForNonMatchingCase()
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