using TwitterClone.Domain.Entities;

namespace TwitterClone.Application.Interfaces;

public interface IUserRepository
{
    IReadOnlyCollection<User> GetAll();
    User? GetById(Guid id);
    User? GetByEmail(string email);
    User Add(User user);
    bool Delete(Guid id);
}
