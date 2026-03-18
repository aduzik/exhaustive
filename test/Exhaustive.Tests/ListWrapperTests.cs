using System.Collections.Immutable;

namespace Exhaustive.Tests;

public class ListWrapperTests
{
    [Test]
    public async Task ListWrappersForIdenticalListsAreEqual()
    {
        ListWrapper<int> list1 = ImmutableList.Create(1, 2, 3, 4, 5);
        ListWrapper<int> list2 = ImmutableList.Create(1, 2, 3, 4, 5);

        await Assert.That(list1).IsEqualTo(list2);
        await Assert.That(list1.GetHashCode()).IsEqualTo(list2.GetHashCode());
    }
}