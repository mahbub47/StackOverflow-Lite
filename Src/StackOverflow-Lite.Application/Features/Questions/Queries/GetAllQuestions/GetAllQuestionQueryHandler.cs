using ErrorOr;
using Microsoft.EntityFrameworkCore;
using StackOverflow_Lite.Application.Contracts;
using StackOverflow_Lite.Application.Core.Abstraction;
using StackOverflow_Lite.Application.Features.Questions.DTOs;
using System.Collections.ObjectModel;

namespace StackOverflow_Lite.Application.Features.Questions.Queries.GetAllQuestions;

/// <summary>
/// QueryHandler for fetching all questions from the database
/// </summary>
/// <param name="dbContext"></param>
/// <param name="userService"></param>
public class GetAllQuestionQueryHandler(
    IApplicationDbContext dbContext,
    IUserService userService) : IQueryHandler<GetAllQuestionQuery, ErrorOr<IEnumerable<QuestionDto>>>
{
    public async Task<ErrorOr<IEnumerable<QuestionDto>>> Handle(GetAllQuestionQuery request, CancellationToken cancellationToken)
    {
        var questions = await dbContext.Questions.AsNoTracking().ToListAsync();
        if (!questions.Any()) return new Collection<QuestionDto>();

        var responseQuestions = new Collection<QuestionDto>();

        foreach (var question in questions)
        {
            var user = await userService.GetUserByIdAsync(question.AutherId.ToString());
            if (user == null) continue;
            var questionTags = await dbContext.QuestionTags.AsNoTracking().Where(qt => qt.QuestionId == question.Id).ToListAsync(cancellationToken);
            var responseTags = new List<string>();

            foreach (var qt in questionTags)
            {
                var tag = await dbContext.Tags.AsNoTracking().Where(t => t.Id == qt.TagId).FirstOrDefaultAsync(cancellationToken);
                responseTags.Add(tag?.Name ?? "unknown");
            }
            responseQuestions.Add(new QuestionDto(
                question.Id.ToString(), 
                question.Title, 
                question.Description, 
                user.UserName, 
                question.Score, 
                question.Answers.Count,
                responseTags));
        }

        return responseQuestions;
    }
}
