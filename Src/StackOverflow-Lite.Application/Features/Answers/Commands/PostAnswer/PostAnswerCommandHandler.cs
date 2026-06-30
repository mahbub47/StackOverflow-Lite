using ErrorOr;
using Microsoft.EntityFrameworkCore;
using StackOverflow_Lite.Application.Contracts;
using StackOverflow_Lite.Application.Core.Abstraction;
using StackOverflow_Lite.Application.Features.Answers.DTOs;
using StackOverflow_Lite.Application.Features.Questions;
using StackOverflow_Lite.Application.Features.User;
using StackOverflow_Lite.Domain.Entities;
using System.Reflection.Metadata;

namespace StackOverflow_Lite.Application.Features.Answers.Commands.PostAnswer;

/// <summary>
/// Command Handler for posing an answer
/// </summary>
/// <param name="dbContext"></param>
/// <param name="userService"></param>
public class PostAnswerCommandHandler(
    IApplicationDbContext dbContext,
    IUserService userService) : ICommandHandler<PostAnswerCommand, ErrorOr<AnswerDto>>
{
    public async Task<ErrorOr<AnswerDto>> Handle(PostAnswerCommand request, CancellationToken cancellationToken)
    {
        var questionId = Guid.TryParse(request.QuestionId, out var result) ? result : Guid.Empty;
        var question = await dbContext.Questions
                                      .Where(q => q.Id == questionId)
                                      .FirstOrDefaultAsync(cancellationToken);
        if (question is null) return QuestionErrors.QuestionNotFound;

        var user = await userService.GetloginUserAsync();
        if (user is null) return UserErrors.UserNotFound;

        var answer = new Answer
        {
            Description = request.Description,
            AutherId = user.Id,
            QuestionId = question.Id,
            IsAccepted = false,
            PostedAt = DateTime.UtcNow,
        };

        await dbContext.Answers.AddAsync(answer);
        await dbContext.SaveChangesAsync();

        return new AnswerDto(
            answer.Id.ToString(),
            answer.Description,
            answer.IsAccepted,
            user,
            answer.PostedAt,
            answer.Score);
    }
}
