using ErrorOr;
using Microsoft.EntityFrameworkCore;
using StackOverflow_Lite.Application.Contracts;
using StackOverflow_Lite.Application.Core.Abstraction;
using StackOverflow_Lite.Application.Features.Questions.DTOs;
using StackOverflow_Lite.Domain.Entities;
using System.Collections.ObjectModel;

namespace StackOverflow_Lite.Application.Features.Questions.Queries.GetQuestionsByTags;

/// <summary>
/// QueryHandler for searching questions by tags
/// </summary>
/// <param name="dbContext"></param>
/// <param name="userService"></param>
public class GetQuestionByTagsQueryHandler(
    IApplicationDbContext dbContext,
    IUserService userService) : IQueryHandler<GetQuestionByTagsQuery, ErrorOr<IEnumerable<QuestionDto>>>
{
    public async Task<ErrorOr<IEnumerable<QuestionDto>>> Handle(GetQuestionByTagsQuery request, CancellationToken cancellationToken)
    {
        var questions = new List<Question>();
        var responseQuestions = new Collection<QuestionDto>();
        if (request.Tags is null) return responseQuestions;

        foreach (var tag in request.Tags)
        {
            var dbTag = await dbContext.Tags
                                       .AsNoTracking()
                                       .Where(t => t.Name.ToLower() == tag.ToLower())
                                       .FirstOrDefaultAsync(cancellationToken);
            if (dbTag is null) continue;
            var tagQuestions = await dbContext.QuestionTags
                                              .Where(qt => qt.TagId == dbTag.Id)
                                              .Select(qt => qt.Question)
                                              .ToListAsync(cancellationToken);
            questions.AddRange(tagQuestions);
        }

        foreach (var question in questions)
        {
            var auther = await userService.GetUserByIdAsync(question.AutherId.ToString());
            if(auther is null) continue;
            var tags = await dbContext.QuestionTags
                                      .Where(qt => qt.QuestionId == question.Id)
                                      .Select(qt => qt.Tag.Name)                   
                                      .ToListAsync(cancellationToken);
            responseQuestions.Add(new QuestionDto(
                question.Id.ToString(),
                question.Title,
                question.Description,
                auther.UserName,
                question.Score,
                question.AcceptedAnswers.Count,
                tags
                ));
        }

        return responseQuestions;
    }
}
