using Microsoft.AspNetCore.Mvc;
using StackOverflow_Lite.Application.Features.Answers.Commands.PostAnswer;
using StackOverflow_Lite.Application.Features.Answers.DTOs;
using StackOverflow_Lite.Host.DTOs;

namespace StackOverflow_Lite.Host.Controllers;

[Route("api/answers")]
public class AnswerController : BaseApiController
{
    [HttpPost("{questionId}")]
    public async Task<ActionResult<AnswerDto>> CreateAnswer([FromRoute] string questionId, [FromBody]CreateAnswerDto request)
    {
        var command = new PostAnswerCommand(questionId, request.Description);
        return ToActionResult(await Mediator.Send(command));
    }
}
