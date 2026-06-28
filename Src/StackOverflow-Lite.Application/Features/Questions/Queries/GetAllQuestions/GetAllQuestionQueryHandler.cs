using ErrorOr;
using Microsoft.EntityFrameworkCore;
using StackOverflow_Lite.Application.Contracts;
using StackOverflow_Lite.Application.Core.Abstraction;
using StackOverflow_Lite.Application.Features.Questions.DTOs;
using System.Collections.ObjectModel;

namespace StackOverflow_Lite.Application.Features.Questions.Queries.GetAllQuestions;

public class GetAllQuestionQueryHandler(
    IApplicationDbContext dbContext,
    IUserService userService) : IQueryHandler<GetAllQuestionQuery, ErrorOr<ICollection<QuestionDto>>>
{
    public async Task<ErrorOr<ICollection<QuestionDto>>> Handle(GetAllQuestionQuery request, CancellationToken cancellationToken)
    {
        var questions = await dbContext.Questions.AsNoTracking().ToListAsync();
        if (!questions.Any()) return new ErrorOr<ICollection<QuestionDto>>();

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
