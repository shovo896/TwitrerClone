using TwitterClone.Application.Dtos;
using TwitterClone.Domain.Entities;

namespace TwitterClone.Application.Mappings;

public static class MappingExtensions
{
    public static UserDto ToDto(this User user) => new(user.Id, user.Username, user.Email, user.CreatedAt);
    public static TweetDto ToDto(this Tweet tweet) => new(tweet.Id, tweet.AuthorId, tweet.Content, tweet.CreatedAt);
}
