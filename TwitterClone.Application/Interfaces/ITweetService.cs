using TwitterClone.Application.Dtos;

namespace TwitterClone.Application.Interfaces;

public interface ITweetService
{
    IReadOnlyCollection<TweetDto> GetAll(Guid? authorId = null);
    TweetDto? GetById(Guid id);
    TweetDto? Create(CreateTweetRequest request);
    TweetDto? Update(Guid id, UpdateTweetRequest request);
    bool Delete(Guid id);
}
