using TwitterClone.Api.Options;
using TwitterClone.Api.Services;
using TwitterClone.Application.Interfaces;
using TwitterClone.Application.Services;
using TwitterClone.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddProblemDetails();
builder.Services.AddSingleton<TweetStore>();
builder.Services.AddSingleton<SocialStore>();
builder.Services.AddSingleton<IUserRepository, UserRepository>();
builder.Services.AddSingleton<ITweetRepository, TweetRepository>();
builder.Services.AddSingleton<IUserService, UserService>();
builder.Services.AddSingleton<ITweetService, TweetService>();
builder.Services.AddSingleton<IBookmarkRepository, BookmarkRepository>();
builder.Services.AddSingleton<IFollowRepository, FollowRepository>();
builder.Services.AddSingleton<ILikeRepository, LikeRepository>();
builder.Services.AddSingleton<IRetweetRepository, RetweetRepository>();
builder.Services.AddSingleton<IMessageRepository, MessageRepository>();
builder.Services.AddSingleton<INotificationRepository, NotificationRepository>();
builder.Services.AddSingleton<IBookmarkService, BookmarkService>();
builder.Services.AddSingleton<IFollowService, FollowService>();
builder.Services.AddSingleton<ILikeService, LikeService>();
builder.Services.AddSingleton<IRetweetService, RetweetService>();
builder.Services.AddSingleton<IMessageService, MessageService>();
builder.Services.AddSingleton<INotificationService, NotificationService>();
builder.Services.AddOptions<TwitterSettings>().Bind(builder.Configuration.GetSection(TwitterSettings.SectionName)).ValidateDataAnnotations().ValidateOnStart();

var app = builder.Build();
app.UseExceptionHandler();
if (app.Environment.IsDevelopment()) { app.UseSwagger(); app.UseSwaggerUI(); }
app.UseHttpsRedirection();
app.MapControllers();
app.MapGet("/health", () => Results.Ok(new { status = "Healthy", utc = DateTime.UtcNow })).WithName("HealthCheck");
app.Run();

public partial class Program;
