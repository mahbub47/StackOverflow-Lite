
using Core.Abstraction_Lite.Application.Abstraction.Core;
using ErrorOr;

namespace StackOverflow_Lite.Application.Features.Questions.Commands.DeleteQuestion;

/// <summary>
/// Command for deleting a question
/// </summary>
/// <param name="questionId"></param>
public record DeleteQuestionCommand(string questionId) : ICommand<ErrorOr<Deleted>>;
