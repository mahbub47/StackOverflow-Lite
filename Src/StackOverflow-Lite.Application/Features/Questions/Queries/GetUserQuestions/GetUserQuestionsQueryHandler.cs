using ErrorOr;
using Microsoft.EntityFrameworkCore;
using StackOverflow_Lite.Application.Contracts;
using StackOverflow_Lite.Application.Core.Abstraction;
using StackOverflow_Lite.Application.Features.Auth;
using StackOverflow_Lite.Application.Features.Questions.DTOs;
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
            var questionTags = question.QuestionTags.Select(q => q.Tag);
            var listTags = new List<string>();
            foreach (var tag in questionTags)
            {
                listTags.Add(tag.Name);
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
