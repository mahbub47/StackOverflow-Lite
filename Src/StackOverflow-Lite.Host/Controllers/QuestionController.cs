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

/// <summary>
/// API Controller for managing questions including creation, update, deletion and retieval
/// </summary>
[Route("api/questions")]
public class QuestionController : BaseApiController
{
    /// <summary>
    /// Retrieves all questions.
    /// </summary>
    /// <returns>An asynchronous operation that returns an HTTP action result containing a collection of question DTOs.</returns>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<QuestionDto>>> GetAllQuestions()
    {
        var request = new GetAllQuestionQuery();
        return ToActionResult(await Mediator.Send(request));
    }

    /// <summary>
    /// Searches for questions that match the specified tags.
    /// </summary>
    /// <param name="tags">The list of tags to filter questions by.</param>
    /// <returns>A collection of questions matching the specified tags.</returns>
    [HttpGet("search")]
    public async Task<ActionResult<IEnumerable<QuestionDto>>> SearchQuestionByTags([FromQuery]List<string> tags)
    {
        var command = new GetQuestionByTagsQuery(tags);
        return ToActionResult(await Mediator.Send(command));
    }

    /// <summary>
    /// Creates a new question based on the provided command.
    /// </summary>
    /// <param name="request">The command containing the details of the question to create.</param>
    /// <returns>An ActionResult containing the response data for the created question.</returns>
    [HttpPost]
    public async Task<ActionResult<CreateQuestionResponseDto>> CreateQuestion([FromBody] PostQuestionCommand request)
    {
        return ToActionResult(await Mediator.Send(request));
    }

    /// <summary>
    /// Retrieves details for a specific question by its identifier.
    /// </summary>
    /// <param name="questionId">The unique identifier of the question.</param>
    /// <returns>An ActionResult containing the question details.</returns>
    [HttpGet("{questionId}")]
    public async Task<ActionResult<QuestionDto>> GetQuestion([FromRoute] string questionId)
    {
        var request = new GetQuestionDetailsQuery(questionId);
        return ToActionResult(await Mediator.Send(request));
    }

    /// <summary>
    /// Updates an existing question with new title and description.
    /// </summary>
    /// <param name="request">The updated question data.</param>
    /// <param name="questionId">The unique identifier of the question to update.</param>
    /// <returns>An ActionResult indicating the outcome of the update operation.</returns>
    [HttpPatch("{questionId}")]
    public async Task<ActionResult> UpdateQuestion([FromBody]UpdateQuestionDto request, [FromRoute] string questionId)
    {
        var command = new UpdateQuestionCommand(questionId, request.Title, request.Description);
        return ToActionResult(await Mediator.Send(command));
    }

    /// <summary>
    /// Deletes a question identified by the specified question ID.
    /// </summary>
    /// <param name="questionId">The unique identifier of the question to delete.</param>
    /// <returns>An ActionResult indicating the outcome of the delete operation.</returns>
    [HttpDelete("{questionId}")]
    public async Task<ActionResult> DeleteQuestion(string questionId)
    {
        var request = new DeleteQuestionCommand(questionId);
        return ToActionResult(await Mediator.Send(request));
    }

    /// <summary>
    /// Retrieves the list of questions created by the authenticated user.
    /// </summary>
    /// <returns>A collection of question data transfer objects for the current user.</returns>
    [HttpGet("myquestions")]
    public async Task<ActionResult<IEnumerable<QuestionDto>>> GetUserQuestions()
    {
        var request = new GetUserQuestionsQuery();
        return ToActionResult(await Mediator.Send(request));
    }
}
