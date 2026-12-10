using System.ComponentModel.DataAnnotations;

namespace TwitterClone.Application.Dtos;

public sealed record CreateUserRequest([Required, StringLength(40, MinimumLength = 2)] string Username, [Required, EmailAddress] string Email);
public sealed record UpdateUserRequest([Required, StringLength(40, MinimumLength = 2)] string Username, [Required, EmailAddress] string Email);
public sealed record UserDto(Guid Id, string Username, string Email, DateTime CreatedAt);
