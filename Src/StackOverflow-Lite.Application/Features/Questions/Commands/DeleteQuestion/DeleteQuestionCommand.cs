
using Core.Abstraction_Lite.Application.Abstraction.Core;
using ErrorOr;

namespace StackOverflow_Lite.Application.Features.Questions.Commands.DeleteQuestion;

public record DeleteQuestionCommand(string questionId) : ICommand<ErrorOr<Deleted>>;
