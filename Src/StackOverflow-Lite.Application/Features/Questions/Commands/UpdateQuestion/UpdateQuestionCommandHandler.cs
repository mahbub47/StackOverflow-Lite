using ErrorOr;
using Microsoft.EntityFrameworkCore;
using StackOverflow_Lite.Application.Contracts;
using StackOverflow_Lite.Application.Core.Abstraction;
using StackOverflow_Lite.Application.Features.Questions.DTOs;
using StackOverflow_Lite.Application.Features.User;

namespace StackOverflow_Lite.Application.Features.Questions.Commands.UpdateQuestion;

public class UpdateQuestionCommandHandler(
    IApplicationDbContext dbContext,
    IUserService userService) : ICommandHandler<UpdateQuestionCommand, ErrorOr<CreateQuestionResponseDto>>
{
    public async Task<ErrorOr<CreateQuestionResponseDto>> Handle(UpdateQuestionCommand request, CancellationToken cancellationToken)
    {
        var questionId = Guid.TryParse(request.QuestionId, out var result) ? result : Guid.Empty;
        var question = await dbContext.Questions.Where(q => q.Id == questionId).FirstOrDefaultAsync(cancellationToken);
        if (question is null) return QuestionErrors.QuestionNotFound;
        var user = await userService.GetloginUserAsync();
        if (user is null) return UserErrors.UserNotFound;
        if (question.AutherId != user.Id) return UserErrors.UserNotFound;
        question.Title = request.Title;
        question.Description = request.Description;

        return new CreateQuestionResponseDto(
            question.Id.ToString(), 
            question.Title, 
            question.Description.ToString(), 
            question.AutherId.ToString(), 
            question.PostedAt);
    }
}
