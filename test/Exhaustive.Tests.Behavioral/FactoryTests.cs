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
        var dog = Pet.FromDog(new Dog(80));

        await Assert.That(dog.Kind).IsEqualTo(PetKind.Dog);
    }

    [Test]
    public async Task ImplicitOperatorsCreateUnionWithCorrectKindAndValue()
    {
        Dog dog = new Dog(80);

        Pet pet = dog;

        await Assert.That(pet.Kind).IsEqualTo(PetKind.Dog);
        await Assert.That(pet.Dog).IsSameReferenceAs(dog);
    }

    [Test]
    public async Task ImplicitOperatorCastsToKindType()
    {
        Dog expected = new(80);

        Pet pet = Pet.FromDog(expected);

        Dog kind = pet;

        await Assert.That(kind).IsSameReferenceAs(expected);
    }

    [Test]
    public async Task ImplicitOperatorThrowsForInvalidKind()
    {
        Pet pet = Pet.FromCat(new Cat());

        void Act()
        {
            Dog dog = pet;
        }

        await Assert.That(Act).Throws<InvalidCastException>();
    }

    [Test]
    public async Task CasesWithSameTypeAreToldApart()
    {
        var ok = Validation.FromOk("text");
        var error = Validation.FromError("text");

        await Assert.That(ok.Kind).IsEqualTo(ValidationKind.Ok);
        await Assert.That(ok.Ok).IsEqualTo("text");
        await Assert.That(error.Kind).IsEqualTo(ValidationKind.Error);
        await Assert.That(error.Error).IsEqualTo("text");
        await Assert.That(ok.Equals(error)).IsFalse();
    }
}