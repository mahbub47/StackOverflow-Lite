
using Microsoft.AspNetCore.Mvc;
using StackOverflow_Lite.Application.Features.Questions.Commands.DeleteQuestion;
using StackOverflow_Lite.Application.Features.Questions.Commands.PostQuestion;
using StackOverflow_Lite.Application.Features.Questions.Commands.UpdateQuestion;
using StackOverflow_Lite.Application.Features.Questions.DTOs;
using StackOverflow_Lite.Application.Features.Questions.Queries.GetAllQuestions;
using StackOverflow_Lite.Application.Features.Questions.Queries.GetQuestionDetails;
using StackOverflow_Lite.Host.DTOs;

namespace StackOverflow_Lite.Host.Controllers;

[Route("api/questions")]
public class QuestionController : BaseApiController
{
    [HttpGet]
    public async Task<ActionResult<ICollection<QuestionDto>>> GetAllQuestions()
    {
        var request = new GetAllQuestionQuery();
        return ToActionResult(await Mediator.Send(request));
    }

    [HttpPost]
    public async Task<ActionResult<CreateQuestionResponseDto>> CreateQuestion([FromBody] PostQuestionCommand request)
    {
        return ToActionResult(await Mediator.Send(request));
    }

    [HttpGet("{questionId}")]
    public async Task<ActionResult<QuestionDetailsDto>> GetQuestion([FromRoute] string questionId)
    {
        var request = new GetQuestionDetailsQuery(questionId);
        return ToActionResult(await Mediator.Send(request));
    }

    [HttpPut("{questionId}")]
    public async Task<ActionResult<CreateQuestionResponseDto>> UpdateQuestion([FromBody]UpdateQuestionDto request, [FromRoute] string questionId)
    {
        var command = new UpdateQuestionCommand(questionId, request.Title, request.Description);
        return ToActionResult(await Mediator.Send(command));
    }

    [HttpDelete("{questionId}")]
    public async Task<ActionResult> DeleteQuestion(string questionId)
    {
        var request = new DeleteQuestionCommand(questionId);
        return ToActionResult(await Mediator.Send(request));
    }
}
