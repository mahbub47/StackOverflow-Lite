using ErrorOr;
using Microsoft.EntityFrameworkCore;
using StackOverflow_Lite.Application.Contracts;
using StackOverflow_Lite.Application.Core.Abstraction;
using StackOverflow_Lite.Application.Features.Answers.DTOs;
using StackOverflow_Lite.Application.Features.Questions.DTOs;
using StackOverflow_Lite.Application.Features.User;

namespace StackOverflow_Lite.Application.Features.Questions.Queries.GetQuestionDetails;

public class GetQuestionDetailsQueryHandler(
    IApplicationDbContext dbContext,
    IUserService userService) : IQueryHandler<GetQuestionDetailsQuery, ErrorOr<QuestionDetailsDto>>
{
    public async Task<ErrorOr<QuestionDetailsDto>> Handle(GetQuestionDetailsQuery request, CancellationToken cancellationToken)
    {
        var questionId = Guid.TryParse(request.QuestionId, out var result);
        var question = await dbContext.Questions.AsNoTracking().Where(q => q.Id == result).FirstOrDefaultAsync(cancellationToken);
        if (question is null) return QuestionErrors.QuestionNotFound;
        var auther = await userService.GetUserByIdAsync(question.AutherId.ToString());
        if (auther is null) return UserErrors.UserNotFound;
        var questionTags = await dbContext.QuestionTags.AsNoTracking().Where(qt => qt.QuestionId == question.Id).ToListAsync(cancellationToken);
        var answers = await dbContext.Answers.AsNoTracking().Where(a => a.QuestionId == question.Id).ToListAsync(cancellationToken);

        List<AnswerDto> answerList = new List<AnswerDto>();
        foreach(var ans in answers)
        {
            var ansAuther = await userService.GetUserByIdAsync(ans.AutherId.ToString());
            answerList.Add(new AnswerDto
            {
                Id = ans.Id.ToString(),
                Content = ans.Description,
                IsAccepted = ans.IsAccepted,
                Score = ans.Score,
                PostedAt = ans.PostedAt,
                User = ansAuther
            });
        }

        var responseTags = new List<string>();

        foreach(var qt in questionTags)
        {
            var tag = await dbContext.Tags.AsNoTracking().Where(t => t.Id == qt.TagId).FirstOrDefaultAsync(cancellationToken);
            responseTags.Add(tag?.Name ?? "unknown");
        }

        return new QuestionDetailsDto
        {
            Id = question.Id.ToString(),
            Title = question.Title,
            Description = question.Description,
            Score = question.Score,
            Tags = responseTags,
            Answers = answerList,
            User = auther
        };
    }
}
