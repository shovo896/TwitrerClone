using Microsoft.AspNetCore.Mvc;
using TwitterClone.Application.Dtos;
using TwitterClone.Application.Generics;
using TwitterClone.Application.Interfaces;
using TwitterClone.Domain.Entities;
using TwitterClone.Utilities.Extensions;

namespace TwitterClone.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class TweetsController(ITweetService tweets) : ControllerBase
{
    [HttpGet]
    public IActionResult GetTweets([FromQuery] Guid? userId) => Ok(tweets.GetAll(userId));
    [HttpGet("{id:guid}")]
    public ActionResult<ApiResponse<TweetDto>> GetTweetById(Guid id) =>
        tweets.GetById(id) is { } tweet
            ? Ok(new ApiResponse<TweetDto>(true, "Tweet retrieved successfully.", tweet))
            : NotFound(new ApiResponse<TweetDto>(false, "Tweet not found.", null));

    [HttpGet("extension-test")]
    public IActionResult TestExtensions()
    {
        var tweet = new Tweet(Guid.NewGuid(), "Learning ASP.NET Core");
        for (var i = 0; i < 100; i++)
            tweet.AddLike();

        return Ok(new { Hashtag = "dotnet".AddToHashTags(), tweet.Likes, IsPopular = tweet.IsPopular() });
    }

    [HttpGet("extension-test-list")]
    public IActionResult TestListExtensions()
    {
        var authorId = Guid.NewGuid();
        Tweet[] samples = [new(authorId, "First tweet content"), new(authorId, "Second tweet content")];
        string[] tags = ["#csharp", "#dotnet", "#webapi"];
        return Ok(new { LastTweetContent = samples.LastOrNull()?.Content, LastTag = tags.LastOrNull() });
    }
    [HttpPost]
    public ActionResult<TweetDto> CreateTweet(CreateTweetRequest request)
    {
        try { var tweet = tweets.Create(request); return tweet is null ? NotFound($"User '{request.AuthorId}' does not exist.") : CreatedAtAction(nameof(GetTweetById), new { id = tweet.Id }, tweet); }
        catch (ArgumentException exception) { return BadRequest(exception.Message); }
    }
    [HttpPut("{id:guid}")]
    public ActionResult<TweetDto> UpdateTweet(Guid id, UpdateTweetRequest request)
    {
        try { return tweets.Update(id, request) is { } tweet ? Ok(tweet) : NotFound(); }
        catch (ArgumentException exception) { return BadRequest(exception.Message); }
    }
    [HttpDelete("{id:guid}")]
    public IActionResult DeleteTweet(Guid id) => tweets.Delete(id) ? NoContent() : NotFound();
}
