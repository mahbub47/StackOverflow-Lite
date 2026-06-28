using ErrorOr;
using Microsoft.AspNetCore.Mvc;
using StackOverflow_Lite.Application.Features.Answers.Commands.AcceptAnswer;
using StackOverflow_Lite.Application.Features.Answers.Commands.DeleteAnswer;
using StackOverflow_Lite.Application.Features.Answers.Commands.PostAnswer;
using StackOverflow_Lite.Application.Features.Answers.Commands.UpdateAnswer;
using StackOverflow_Lite.Application.Features.Answers.DTOs;
using StackOverflow_Lite.Application.Features.Answers.Queries.GetQuestionAnswers;
using StackOverflow_Lite.Application.Features.Answers.Queries.GetUserAnswers;
using StackOverflow_Lite.Host.DTOs;

namespace StackOverflow_Lite.Host.Controllers;

[Route("api/answers")]
public class AnswerController : BaseApiController
{
    [HttpPost("/api/questions/{questionId}/answers")]
    public async Task<ActionResult<AnswerDto>> CreateAnswer([FromRoute] string questionId, [FromBody] CreateAnswerDto request)
    {
        var command = new PostAnswerCommand(questionId, request.Description);
        return ToActionResult(await Mediator.Send(command));
    }

    [HttpGet("/api/questions/{questionId}/answers")]
    public async Task<ActionResult<IEnumerable<AnswerDto>>> GetQuestionAnswers(string questionId)
    {
        var request = new GetQuestionAnswesQuery(questionId);
        return ToActionResult(await Mediator.Send(request));
    }

    [HttpPatch("/api/questions/{questionId}/answers/{answerId}/accept/{isAccepted:bool}")]
    public async Task<ActionResult<Success>> AcceptAnswer(
        [FromRoute]string questionId, 
        [FromRoute]string answerId, 
        [FromRoute]bool isAccepted)
    {
        var command = new AcceptAnswerCommand(questionId, answerId, isAccepted);
        return ToActionResult(await Mediator.Send(command));
    }

    [HttpPatch("{answerId}")]
    public async Task<ActionResult> UpdateAnswer([FromRoute]string answerId, [FromBody]UpdateAnswerDto request)
    {
        var command = new UpdateAnswerCommand(answerId, request.Descriotion);
        return ToActionResult(await Mediator.Send(command));
    }

    [HttpDelete("{answerId}")]
    public async Task<ActionResult> DeleteAnswer([FromRoute]string answerId)
    {
        var command = new DeleteAnsweCommand(answerId);
        return ToActionResult(await Mediator.Send(command));
    }

    [HttpGet("myanswers")]
    public async Task<ActionResult<IEnumerable<AnswerDto>>> GetUserAnswers()
    {
        var request = new GetUserAnswersQuery();
        return ToActionResult(await Mediator.Send(request));
    }
}
