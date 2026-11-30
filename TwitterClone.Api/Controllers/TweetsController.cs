using Microsoft.AspNetCore.Mvc;
using TwitterClone.Application.Dtos;
using TwitterClone.Application.Interfaces;

namespace TwitterClone.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class TweetsController(ITweetService tweets) : ControllerBase
{
    [HttpGet]
    public IActionResult GetTweets([FromQuery] Guid? userId) => Ok(tweets.GetAll(userId));
    [HttpGet("{id:guid}")]
    public ActionResult<TweetDto> GetTweetById(Guid id) => tweets.GetById(id) is { } tweet ? Ok(tweet) : NotFound();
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
