using Microsoft.AspNetCore.Mvc;
using StackOverflow_Lite.Application.Features.Questions.Commands.DeleteQuestion;
using StackOverflow_Lite.Application.Features.Questions.Commands.PostQuestion;
using StackOverflow_Lite.Application.Features.Questions.Commands.UpdateQuestion;
using StackOverflow_Lite.Application.Features.Questions.DTOs;
using StackOverflow_Lite.Application.Features.Questions.Queries.GetAllQuestions;
using StackOverflow_Lite.Application.Features.Questions.Queries.GetQuestionDetails;
using StackOverflow_Lite.Application.Features.Questions.Queries.GetQuestionsByTags;
using StackOverflow_Lite.Application.Features.Questions.Queries.GetUserQuestions;
using StackOverflow_Lite.Host.DTOs;

namespace StackOverflow_Lite.Host.Controllers;

[Route("api/questions")]
public class QuestionController : BaseApiController
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<QuestionDto>>> GetAllQuestions()
    {
        var request = new GetAllQuestionQuery();
        return ToActionResult(await Mediator.Send(request));
    }

    [HttpGet("search")]
    public async Task<ActionResult<IEnumerable<QuestionDto>>> SearchQuestionByTags([FromQuery]List<string> tags)
    {
        var command = new GetQuestionByTagsQuery(tags);
        return ToActionResult(await Mediator.Send(command));
    }

    [HttpPost]
    public async Task<ActionResult<CreateQuestionResponseDto>> CreateQuestion([FromBody] PostQuestionCommand request)
    {
        return ToActionResult(await Mediator.Send(request));
    }

    [HttpGet("{questionId}")]
    public async Task<ActionResult<QuestionDto>> GetQuestion([FromRoute] string questionId)
    {
        var request = new GetQuestionDetailsQuery(questionId);
        return ToActionResult(await Mediator.Send(request));
    }

    [HttpPatch("{questionId}")]
    public async Task<ActionResult> UpdateQuestion([FromBody]UpdateQuestionDto request, [FromRoute] string questionId)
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

    [HttpGet("myquestions")]
    public async Task<ActionResult<IEnumerable<QuestionDto>>> GetUserQuestions()
    {
        var request = new GetUserQuestionsQuery();
        return ToActionResult(await Mediator.Send(request));
    }
}
