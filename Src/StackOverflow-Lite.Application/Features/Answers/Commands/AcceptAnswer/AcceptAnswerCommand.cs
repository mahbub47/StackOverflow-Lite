using Core.Abstraction_Lite.Application.Abstraction.Core;
using ErrorOr;
using StackOverflow_Lite.Application.Core.Abstraction;

namespace StackOverflow_Lite.Application.Features.Answers.Commands.AcceptAnswer;

/// <summary>
/// Command DTO for accepting and unaccepting an answer
/// </summary>
/// <param name="QuestionId"></param>
/// <param name="AnswerId"></param>
/// <param name="IsAccepted"></param>
public record AcceptAnswerCommand(
    string QuestionId, 
    string AnswerId, 
    bool IsAccepted) : ICommand<ErrorOr<Success>>, ITransactionalCommand;
