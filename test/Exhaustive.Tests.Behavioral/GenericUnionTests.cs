using Playground;

namespace Exhaustive.Tests.Behavioral;

public class GenericUnionTests
{
    [Test]
    public async Task GenericUnionFactoryMethodCreatesUnionWithCorrectKindAndValue()
    {
        TestError error = new TestError.BadVibesError();

        Result<TestError> testResult = Result<TestError>.FromError(error);

        await Assert.That(testResult.Kind).IsEqualTo(ResultKind.Error);
        await Assert.That(testResult.Error).IsSameReferenceAs(error);
    }

    [Test]
    public async Task UnionsWithSameKindAreEqualWhenReferenceTypeArgumentIsUnset()
    {
        Result<TestError> left = Result<TestError>.FromSuccess(new Success());
        Result<TestError> right = Result<TestError>.FromSuccess(new Success());

        await Assert.That(left.Equals(right)).IsTrue();
        await Assert.That(left.GetHashCode()).IsEqualTo(right.GetHashCode());
    }

    [Test]
    public async Task UnionsWithReferenceTypeArgumentCompareByValue()
    {
        Result<TestError> badVibes = Result<TestError>.FromError(new TestError.BadVibesError());
        Result<TestError> otherBadVibes = Result<TestError>.FromError(new TestError.BadVibesError());
        Result<TestError> haunted = Result<TestError>.FromError(new TestError.HauntedError());

        await Assert.That(badVibes.Equals(otherBadVibes)).IsTrue();
        await Assert.That(badVibes.Equals(haunted)).IsFalse();
    }
}