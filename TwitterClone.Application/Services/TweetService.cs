using TwitterClone.Application.Dtos;
using TwitterClone.Application.Interfaces;
using TwitterClone.Application.Mappings;
using TwitterClone.Domain.Entities;

namespace TwitterClone.Application.Services;

public sealed class TweetService(ITweetRepository tweets, IUserRepository users) : ITweetService
{
    public IReadOnlyCollection<TweetDto> GetAll(Guid? authorId = null) => tweets.GetAll(authorId).OrderByDescending(tweet => tweet.CreatedAt).Select(tweet => tweet.ToDto()).ToArray();
    public TweetDto? GetById(Guid id) => tweets.GetById(id)?.ToDto();

    public TweetDto? Create(CreateTweetRequest request)
    {
        if (users.GetById(request.AuthorId) is null) return null;
        return tweets.Add(new Tweet(request.AuthorId, request.Content)).ToDto();
    }

    public TweetDto? Update(Guid id, UpdateTweetRequest request)
    {
        var tweet = tweets.GetById(id);
        if (tweet is null) return null;
        tweet.SetContent(request.Content);
        return tweet.ToDto();
    }

    public bool Delete(Guid id) => tweets.Delete(id);
}
