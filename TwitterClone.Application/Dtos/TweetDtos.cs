using System.ComponentModel.DataAnnotations;

namespace TwitterClone.Application.Dtos;

public sealed record CreateTweetRequest([Required] Guid AuthorId, [Required, StringLength(280, MinimumLength = 1)] string Content);
public sealed record UpdateTweetRequest([Required, StringLength(280, MinimumLength = 1)] string Content);
public sealed record TweetDto(Guid Id, Guid AuthorId, string Content, DateTime CreatedAt);
