using Core.Abstraction_Lite.Application.Abstraction.Core;
using ErrorOr;
using StackOverflow_Lite.Application.Core.Abstraction;

namespace StackOverflow_Lite.Application.Features.Votes.Commands.VoteQuestion;

/// <summary>
/// Command for voting a question
/// </summary>
/// <param name="QuestionId"></param>
/// <param name="Value"></param>
public record VoteQuestionCommand(string QuestionId, int Value) : ICommand<ErrorOr<Success>>, ITransactionalCommand;
