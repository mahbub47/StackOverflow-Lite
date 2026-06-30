using Core.Abstraction_Lite.Application.Abstraction.Core;
using ErrorOr;
using StackOverflow_Lite.Application.Core.Abstraction;
using StackOverflow_Lite.Application.Features.Questions.DTOs;

namespace StackOverflow_Lite.Application.Features.Questions.Commands.PostQuestion;

/// <summary>
/// Command for posting a question 
/// </summary>
/// <param name="Title"></param>
/// <param name="Description"></param>
/// <param name="Tags"></param>
public record PostQuestionCommand(
    string Title,
    string Description,
    List<string> Tags) : ICommand<ErrorOr<CreateQuestionResponseDto>>, ITransactionalCommand;
