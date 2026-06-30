using Microsoft.AspNetCore.Mvc;
using StackOverflow_Lite.Application.Features.Votes.Commands.VoteAnswer;
using StackOverflow_Lite.Application.Features.Votes.Commands.VoteQuestion;
using StackOverflow_Lite.Application.Features.Votes.Queries.GetAnswerVotes;
using StackOverflow_Lite.Application.Features.Votes.Queries.GetQuestionVotes;
using StackOverflow_Lite.Host.DTOs;

namespace StackOverflow_Lite.Host.Controllers;

/// <summary>
/// API Controller for managing Vote creating and fetching
/// </summary>
[Route("api/votes")]
public class VoteController : BaseApiController
{
    /// <summary>
    /// Registers a vote for a question.
    /// </summary>
    /// <param name="questionId">The unique identifier of the question to vote on.</param>
    /// <param name="request">The vote details.</param>
    /// <returns>An ActionResult indicating the outcome of the operation.</returns>
    [HttpPost("question/{questionId}")]
    public async Task<ActionResult> VoteQuestion(
        [FromRoute]string questionId,
        [FromBody]VoteDto request)
    {
        var command = new VoteQuestionCommand(questionId, request.Vote);
        return ToActionResult(await Mediator.Send(command));
    }

    /// <summary>
    /// Registers a vote for the specified answer.
    /// </summary>
    /// <param name="answerId">The unique identifier of the answer to vote for.</param>
    /// <param name="request">The vote details.</param>
    /// <returns>An HTTP response indicating the result of the vote operation.</returns>
    [HttpPost("answer/{answerId}")]
    public async Task<ActionResult> VoteAnswer(
        [FromRoute] string answerId,
        [FromBody] VoteDto request)
    {
        var command = new VoteAnswerCommand(answerId, request.Vote);
        return ToActionResult(await Mediator.Send(command));
    }

    /// <summary>
    /// Retrieves the total number of votes for the specified question.
    /// </summary>
    /// <param name="questionId">The unique identifier of the question.</param>
    /// <returns>An ActionResult containing the total vote count for the question.</returns>
    [HttpGet("question/{questionId}")]
    public async Task<ActionResult<int>> GetQuestionVotes([FromRoute] string questionId)
    {
        var command = new GetQuestionVotesQuery(questionId);
        return ToActionResult(await Mediator.Send(command));
    }

    /// <summary>
    /// Retrieves the number of votes for the specified answer.
    /// </summary>
    /// <param name="answerId">The unique identifier of the answer.</param>
    /// <returns>An ActionResult containing the vote count for the answer.</returns>
    [HttpGet("answer/{answerId}")]
    public async Task<ActionResult<int>> GetAnswerVotes([FromRoute] string answerId)
    {
        var command = new GetAnswerVotesQuery(answerId);
        return ToActionResult(await Mediator.Send(command));
    }
}
