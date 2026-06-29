using Core.Abstraction_Lite.Application.Abstraction.Core;
using ErrorOr;

namespace StackOverflow_Lite.Application.Features.Votes.Commands.VoteQuestion;

public record VoteQuestionCommand(string QuestionId, int Value) : ICommand<ErrorOr<Success>>;
