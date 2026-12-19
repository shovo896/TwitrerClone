using TwitterClone.Domain.Entities;

namespace TwitterClone.Utilities.Extensions;

public static class TweetExtensions
{
    public static bool IsPopular(this Tweet tweet) => tweet.Likes >= 100;
}
