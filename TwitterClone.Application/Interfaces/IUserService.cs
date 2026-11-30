using TwitterClone.Application.Dtos;

namespace TwitterClone.Application.Interfaces;

public interface IUserService
{
    IReadOnlyCollection<UserDto> GetAll();
    UserDto? GetById(Guid id);
    UserDto? Create(CreateUserRequest request);
    UserDto? Update(Guid id, UpdateUserRequest request);
    bool Delete(Guid id);
}
