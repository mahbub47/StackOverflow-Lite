using Core.Abstraction_Lite.Application.Abstraction.Core;
using ErrorOr;
using StackOverflow_Lite.Application.Core.Abstraction;
using StackOverflow_Lite.Application.Features.Questions.DTOs;

namespace StackOverflow_Lite.Application.Features.Questions.Commands.UpdateQuestion;

public record UpdateQuestionCommand(
    string QuestionId, 
    string Title, 
    string Description) : ICommand<ErrorOr<CreateQuestionResponseDto>>, ITransactionalCommand;
