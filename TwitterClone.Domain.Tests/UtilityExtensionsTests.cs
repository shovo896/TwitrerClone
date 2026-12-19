using TwitterClone.Domain.Entities;
using TwitterClone.Utilities.Extensions;

namespace TwitterClone.Domain.Tests;

public class UtilityExtensionsTests
{
    [Theory]
    [InlineData("dotnet")]
    [InlineData(" #dotnet ")]
    public void HashtagHasOnePrefix(string value) => Assert.Equal("#dotnet", value.AddToHashTags());

    [Fact]
    public void LastOrNullHandlesNullEmptyAndPopulatedLists()
    {
        IReadOnlyList<string>? missing = null;
        Assert.Null(missing.LastOrNull());
        Assert.Null(Array.Empty<string>().LastOrNull());
        Assert.Equal("last", new[] { "first", "last" }.LastOrNull());
    }

    [Fact]
    public void PopularityStartsAtOneHundredLikes()
    {
        var tweet = new Tweet(Guid.NewGuid(), "A sample tweet");
        for (var i = 0; i < 99; i++)
            tweet.AddLike();
        Assert.False(tweet.IsPopular());
        tweet.AddLike();
        Assert.True(tweet.IsPopular());
    }
}
