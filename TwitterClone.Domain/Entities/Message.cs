using TwitterClone.Domain.Shared;
namespace TwitterClone.Domain.Entities;
public sealed class Message : BaseEntity
{
    public Message(Guid senderId, Guid recipientId, string content) : base(senderId) { if (senderId == Guid.Empty || recipientId == Guid.Empty || senderId == recipientId) throw new ArgumentException("Valid distinct users are required."); if (string.IsNullOrWhiteSpace(content)) throw new ArgumentException("Content is required.", nameof(content)); SenderId = senderId; RecipientId = recipientId; Content = content.Trim(); SentAt = CreatedAt; }
    public Guid SenderId { get; } public Guid RecipientId { get; } public string Content { get; private set; } public DateTime SentAt { get; } public bool IsRead { get; private set; }
    public void Edit(string content) { if (string.IsNullOrWhiteSpace(content)) throw new ArgumentException("Content is required.", nameof(content)); Content = content.Trim(); }
    public void MarkRead() => IsRead = true;
}
