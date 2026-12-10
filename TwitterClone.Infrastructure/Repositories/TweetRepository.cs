using System.Collections.Concurrent;
using TwitterClone.Application.Interfaces;
using TwitterClone.Domain.Entities;

namespace TwitterClone.Infrastructure.Repositories;

public sealed class TweetRepository : ITweetRepository
{
    private readonly ConcurrentDictionary<Guid, Tweet> _tweets = new();
    public IReadOnlyCollection<Tweet> GetAll(Guid? authorId = null) => _tweets.Values.Where(tweet => authorId is null || tweet.AuthorId == authorId).ToArray();
    public Tweet? GetById(Guid id) => _tweets.GetValueOrDefault(id);
    public Tweet Add(Tweet tweet) { _tweets[tweet.Id] = tweet; return tweet; }
    public bool Delete(Guid id) => _tweets.TryRemove(id, out _);
}
