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

/// <summary>
/// API controller for managing answers to questions, including creation, retrieval, update, acceptance, and deletion
/// operations.
/// </summary>
[Route("api/answers")]
public class AnswerController : BaseApiController
{
    /// <summary>
    /// Creates a new answer for the specified question.
    /// </summary>
    /// <param name="questionId">The identifier of the question to answer.</param>
    /// <param name="request">The data for the answer to create.</param>
    /// <returns>An ActionResult containing the created answer.</returns>
    [HttpPost("/api/questions/{questionId}/answers")]
    public async Task<ActionResult<AnswerDto>> CreateAnswer([FromRoute] string questionId, [FromBody] CreateAnswerDto request)
    {
        var command = new PostAnswerCommand(questionId, request.Description);
        return ToActionResult(await Mediator.Send(command));
    }

    /// <summary>
    /// Retrieves the answers for a specified question.
    /// </summary>
    /// <param name="questionId">The unique identifier of the question.</param>
    /// <returns>A collection of answer data transfer objects for the specified question.</returns>
    [HttpGet("/api/questions/{questionId}/answers")]
    public async Task<ActionResult<IEnumerable<AnswerDto>>> GetQuestionAnswers(string questionId)
    {
        var request = new GetQuestionAnswesQuery(questionId);
        return ToActionResult(await Mediator.Send(request));
    }

    /// <summary>
    /// Updates the acceptance status of an answer for a specified question.
    /// </summary>
    /// <param name="questionId">The unique identifier of the question.</param>
    /// <param name="answerId">The unique identifier of the answer.</param>
    /// <param name="isAccepted">A value indicating whether the answer is accepted.</param>
    /// <returns>An ActionResult indicating the outcome of the operation.</returns>
    [HttpPatch("/api/questions/{questionId}/answers/{answerId}/accept/{isAccepted:bool}")]
    public async Task<ActionResult> AcceptAnswer(
        [FromRoute]string questionId, 
        [FromRoute]string answerId, 
        [FromRoute]bool isAccepted)
    {
        var command = new AcceptAnswerCommand(questionId, answerId, isAccepted);
        return ToActionResult(await Mediator.Send(command));
    }

    /// <summary>
    /// Updates an existing answer with new information.
    /// </summary>
    /// <param name="answerId">The unique identifier of the answer to update.</param>
    /// <param name="request">The data transfer object containing updated answer details.</param>
    /// <returns>An ActionResult indicating the outcome of the update operation.</returns>
    [HttpPatch("{answerId}")]
    public async Task<ActionResult> UpdateAnswer([FromRoute]string answerId, [FromBody]UpdateAnswerDto request)
    {
        var command = new UpdateAnswerCommand(answerId, request.Descriotion);
        return ToActionResult(await Mediator.Send(command));
    }

    /// <summary>
    /// Deletes an answer by its unique identifier.
    /// </summary>
    /// <param name="answerId">The unique identifier of the answer to delete.</param>
    /// <returns>An ActionResult indicating the outcome of the delete operation.</returns>
    [HttpDelete("{answerId}")]
    public async Task<ActionResult> DeleteAnswer([FromRoute]string answerId)
    {
        var command = new DeleteAnsweCommand(answerId);
        return ToActionResult(await Mediator.Send(command));
    }

    /// <summary>
    /// Retrieves the answers submitted by the current user.
    /// </summary>
    /// <returns>A collection of user answers wrapped in an ActionResult.</returns>
    [HttpGet("myanswers")]
    public async Task<ActionResult<IEnumerable<AnswerDto>>> GetUserAnswers()
    {
        var request = new GetUserAnswersQuery();
        return ToActionResult(await Mediator.Send(request));
    }
}
