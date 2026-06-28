using Core.Abstraction_Lite.Application.Abstraction.Core;
using ErrorOr;
using StackOverflow_Lite.Application.Core.Abstraction;

namespace StackOverflow_Lite.Application.Features.Answers.Commands.AcceptAnswer;

public record AcceptAnswerCommand(
    string QuestionId, 
    string AnswerId, 
    bool IsAccepted) : ICommand<ErrorOr<Success>>, ITransactionalCommand;
