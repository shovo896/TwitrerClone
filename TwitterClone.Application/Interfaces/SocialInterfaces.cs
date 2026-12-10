using TwitterClone.Application.Dtos;
using TwitterClone.Domain.Entities;
namespace TwitterClone.Application.Interfaces;
public interface IBookmarkService { IReadOnlyCollection<BookmarkDto> Get(Guid? userId); BookmarkDto? GetById(Guid id); BookmarkDto? Create(CreateBookmarkRequest request); bool Delete(Guid id); }
public interface IFollowService { IReadOnlyCollection<FollowDto> Get(Guid? followerId, Guid? followeeId); FollowDto? GetById(Guid id); FollowDto? Create(CreateFollowRequest request); bool Delete(Guid id); }
public interface ILikeService { IReadOnlyCollection<LikeDto> Get(Guid? userId, Guid? tweetId); LikeDto? GetById(Guid id); LikeDto? Create(CreateLikeRequest request); bool Delete(Guid id); }
public interface IRetweetService { IReadOnlyCollection<RetweetDto> Get(Guid? userId, Guid? tweetId); RetweetDto? GetById(Guid id); RetweetDto? Create(CreateRetweetRequest request); bool Delete(Guid id); }
public interface IMessageService { IReadOnlyCollection<MessageDto> Get(Guid? senderId, Guid? recipientId); IReadOnlyCollection<MessageDto> Conversation(Guid userId, Guid otherUserId); MessageDto? GetById(Guid id); MessageDto? Create(CreateMessageRequest request); MessageDto? Update(Guid id, UpdateMessageRequest request); MessageDto? MarkRead(Guid id); bool Delete(Guid id); }
public interface INotificationService { IReadOnlyCollection<NotificationDto> Get(Guid? userId, string? type, bool? isRead); NotificationDto? GetById(Guid id); NotificationDto? Create(CreateNotificationRequest request); NotificationDto? MarkRead(Guid id); int MarkAllRead(Guid userId); bool Delete(Guid id); }
public interface IBookmarkRepository { IReadOnlyCollection<Bookmark> Get(Guid? userId); Bookmark? GetById(Guid id); Bookmark Add(Bookmark entity); bool Delete(Guid id); }
public interface IFollowRepository { IReadOnlyCollection<Follow> Get(Guid? followerId, Guid? followeeId); Follow? GetById(Guid id); Follow Add(Follow entity); bool Delete(Guid id); }
public interface ILikeRepository { IReadOnlyCollection<Like> Get(Guid? userId, Guid? tweetId); Like? GetById(Guid id); Like Add(Like entity); bool Delete(Guid id); }
public interface IRetweetRepository { IReadOnlyCollection<Retweet> Get(Guid? userId, Guid? tweetId); Retweet? GetById(Guid id); Retweet Add(Retweet entity); bool Delete(Guid id); }
public interface IMessageRepository { IReadOnlyCollection<Message> Get(Guid? senderId, Guid? recipientId); IReadOnlyCollection<Message> Conversation(Guid userId, Guid otherUserId); Message? GetById(Guid id); Message Add(Message entity); Message Update(Message entity); bool Delete(Guid id); }
public interface INotificationRepository { IReadOnlyCollection<SocialNotification> Get(Guid? userId, string? type, bool? isRead); SocialNotification? GetById(Guid id); SocialNotification Add(SocialNotification entity); SocialNotification Update(SocialNotification entity); bool Delete(Guid id); }
