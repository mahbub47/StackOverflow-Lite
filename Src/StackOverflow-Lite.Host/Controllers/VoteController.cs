using Microsoft.AspNetCore.Mvc;
using StackOverflow_Lite.Application.Features.Votes.Commands.VoteAnswer;
using StackOverflow_Lite.Application.Features.Votes.Commands.VoteQuestion;
using StackOverflow_Lite.Application.Features.Votes.Queries.GetAnswerVotes;
using StackOverflow_Lite.Application.Features.Votes.Queries.GetQuestionVotes;
using StackOverflow_Lite.Host.DTOs;

namespace StackOverflow_Lite.Host.Controllers;

[Route("api/votes")]
public class VoteController : BaseApiController
{
    [HttpPost("question/{questionId}")]
    public async Task<ActionResult> VoteQuestion(
        [FromRoute]string questionId,
        [FromBody]VoteDto request)
    {
        var command = new VoteQuestionCommand(questionId, request.Vote);
        return ToActionResult(await Mediator.Send(command));
    }

    [HttpPost("answer/{answerId}")]
    public async Task<ActionResult> VoteAnswer(
        [FromRoute] string answerId,
        [FromBody] VoteDto request)
    {
        var command = new VoteAnswerCommand(answerId, request.Vote);
        return ToActionResult(await Mediator.Send(command));
    }

    [HttpGet("question/{questionId}")]
    public async Task<ActionResult<int>> GetQuestionVotes([FromRoute] string questionId)
    {
        var command = new GetQuestionVotesQuery(questionId);
        return ToActionResult(await Mediator.Send(command));
    }

    [HttpGet("answer/{answerId}")]
    public async Task<ActionResult<int>> GetAnswerVotes([FromRoute] string answerId)
    {
        var command = new GetAnswerVotesQuery(answerId);
        return ToActionResult(await Mediator.Send(command));
    }
}
