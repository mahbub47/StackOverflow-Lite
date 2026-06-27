
using Microsoft.AspNetCore.Mvc;
using StackOverflow_Lite.Application.Features.Questions.Commands.PostQuestion;
using StackOverflow_Lite.Application.Features.Questions.DTOs;
using StackOverflow_Lite.Application.Features.Questions.Queries.GetAllQuestions;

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
    public async Task<ActionResult<CreateQuestionResponseDto>> CreateQuestion([FromBody]PostQuestionCommand request)
    {
        return ToActionResult(await Mediator.Send(request));
    }
}
