using Core.Abstraction_Lite.Application.Abstraction.Core;
using ErrorOr;
using StackOverflow_Lite.Application.Core.Abstraction;

namespace StackOverflow_Lite.Application.Features.Questions.Commands.UpdateQuestion;

/// <summary>
/// Command for updating a question
/// </summary>
/// <param name="QuestionId"></param>
/// <param name="Title"></param>
/// <param name="Description"></param>
public record UpdateQuestionCommand(
    string QuestionId, 
    string Title, 
    string Description) : ICommand<ErrorOr<Updated>>;
