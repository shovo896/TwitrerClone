using TwitterClone.Domain.Entities;

namespace TwitterClone.Application.Interfaces;

public interface ITweetRepository
{
    IReadOnlyCollection<Tweet> GetAll(Guid? authorId = null);
    Tweet? GetById(Guid id);
    Tweet Add(Tweet tweet);
    bool Delete(Guid id);
}
