using ErrorOr;
using Microsoft.EntityFrameworkCore;
using StackOverflow_Lite.Application.Contracts;
using StackOverflow_Lite.Application.Core.Abstraction;
using StackOverflow_Lite.Application.Features.Auth;
using StackOverflow_Lite.Application.Features.Questions.DTOs;
using StackOverflow_Lite.Domain.Entities;
using System.Collections.ObjectModel;

namespace StackOverflow_Lite.Application.Features.Questions.Queries.GetUserQuestions;

public class GetUserQuestionsQueryHandler(
    IApplicationDbContext dbContext,
    IUserService userService) : IQueryHandler<GetUserQuestionsQuery, ErrorOr<IEnumerable<QuestionDto>>>
{
    public async Task<ErrorOr<IEnumerable<QuestionDto>>> Handle(GetUserQuestionsQuery request, CancellationToken cancellationToken)
    {
        var user = await userService.GetloginUserAsync();
        if (user is null) return AuthErrors.UnauthorizedError;
        var questions = await dbContext.Questions.AsNoTracking().Where(q => q.AutherId == user.Id).ToListAsync();

        var responseQuestions = new Collection<QuestionDto>();

        foreach (var question in questions)
        {
            var questionTags = await dbContext.QuestionTags.AsNoTracking().Where(qt => qt.QuestionId == question.Id).ToListAsync(cancellationToken);
            var listTags = new List<string>();
            foreach (var qt in questionTags)
            {
                var tag = await dbContext.Tags.AsNoTracking().Where(t => t.Id == qt.TagId).FirstOrDefaultAsync(cancellationToken);
                listTags.Add(tag?.Name ?? "unknown");
            }
            responseQuestions.Add(new QuestionDto
            (            
                question.Id.ToString(),
                question.Title,
                question.Description,
                user.UserName,
                question.Score,
                question.AcceptedAnswers.Count(),
                listTags
            ));
        }

        return responseQuestions;
    }
}
