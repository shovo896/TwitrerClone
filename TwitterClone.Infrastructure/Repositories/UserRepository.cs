using System.Collections.Concurrent;
using TwitterClone.Application.Interfaces;
using TwitterClone.Domain.Entities;

namespace TwitterClone.Infrastructure.Repositories;

public sealed class UserRepository : IUserRepository
{
    private readonly ConcurrentDictionary<Guid, User> _users = new();

    public UserRepository()
    {
        var seed = new User("Shuvo", "shuvo@example.com");
        _users[seed.Id] = seed;
    }

    public IReadOnlyCollection<User> GetAll() => _users.Values.ToArray();
    public User? GetById(Guid id) => _users.GetValueOrDefault(id);
    public User? GetByEmail(string email) => _users.Values.FirstOrDefault(user => user.Email.Equals(email.Trim(), StringComparison.OrdinalIgnoreCase));
    public User Add(User user) { _users[user.Id] = user; return user; }
    public bool Delete(Guid id) => _users.TryRemove(id, out _);
}
