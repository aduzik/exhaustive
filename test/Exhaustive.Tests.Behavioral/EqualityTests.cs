using Playground;

namespace Exhaustive.Tests.Behavioral;

public class EqualityTests
{
    [Test]
    public async Task EqualUnionsHaveEqualHashCodes()
    {
        Pet testPet = new Dog(80);
        Pet expectedPet = new Dog(80);

        await Assert.That(testPet.GetHashCode()).IsEqualTo(expectedPet.GetHashCode());
    }

    [Test]
    public async Task UnequalUnionsHaveUnequalHashCodes()
    {
        Pet testPet = new Dog(80);
        Pet expectedPet = new Cat();

        await Assert.That(testPet.GetHashCode()).IsNotEqualTo(expectedPet.GetHashCode());
    }

    [Test]
    public async Task EqualUnionsHaveObjectEquality()
    {
        Pet testPet = new Dog(80);
        Pet expectedPet = new Dog(80);

        await Assert.That(Equals(testPet, expectedPet)).IsTrue();
    }

    [Test]
    public async Task UnequalUnionsDoNotHaveObjectEquality()
    {
        Pet testPet = new Dog(80);
        Pet expectedPet = new Cat();

        await Assert.That(Equals(testPet, expectedPet)).IsFalse();
    }

    [Test]
    public async Task EqualUnionsHaveEquatableEquality()
    {
        Pet testPet = new Dog(80);
        Pet expectedPet = new Dog(80);

        await Assert.That(testPet.Equals(expectedPet)).IsTrue();
    }

    [Test]
    public async Task UnequalUnionsDoNotHaveEquatableEquality()
    {
        Pet testPet = new Dog(80);
        Pet expectedPet = new Cat();

        await Assert.That(testPet.Equals(expectedPet)).IsFalse();
    }

    [Test]
    public async Task EqualUnionsHaveOperatorEquality()
    {
        Pet testPet = new Dog(80);
        Pet expectedPet = new Dog(80);

        await Assert.That(testPet == expectedPet).IsTrue();
    }

    [Test]
    public async Task EqualUnionsDoNotHaveOperatorInequality()
    {
        Pet testPet = new Dog(80);
        Pet expectedPet = new Dog(80);

        await Assert.That(testPet != expectedPet).IsFalse();
    }

    [Test]
    public async Task UnequalUnionsHaveOperatorInequality()
    {
        Pet testPet = new Dog(80);
        Pet expectedPet = new Cat();

        await Assert.That(testPet != expectedPet).IsTrue();
    }

    [Test]
    public async Task UnequalUnionsDoNotHaveOperatorEquality()
    {
        Pet testPet = new Dog(80);
        Pet expectedPet = new Cat();

        await Assert.That(testPet == expectedPet).IsFalse();
    }
}