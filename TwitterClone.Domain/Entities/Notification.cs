using TwitterClone.Domain.Shared;
namespace TwitterClone.Domain.Entities;
public sealed class SocialNotification : BaseEntity
{
    public SocialNotification(Guid userId, string type, string content) : base(userId) { if (userId == Guid.Empty) throw new ArgumentException("User is required."); if (string.IsNullOrWhiteSpace(type) || string.IsNullOrWhiteSpace(content)) throw new ArgumentException("Type and content are required."); UserId = userId; Type = type.Trim(); Content = content.Trim(); }
    public Guid UserId { get; } public string Type { get; } public string Content { get; } public bool IsRead { get; private set; } public void MarkRead() => IsRead = true;
}
