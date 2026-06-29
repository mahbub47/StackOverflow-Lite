using ErrorOr;
using Microsoft.EntityFrameworkCore;
using StackOverflow_Lite.Application.Contracts;
using StackOverflow_Lite.Application.Core.Abstraction;
using StackOverflow_Lite.Application.Features.Answers.DTOs;
using StackOverflow_Lite.Application.Features.Questions;
using System.Collections.ObjectModel;

namespace StackOverflow_Lite.Application.Features.Answers.Queries.GetQuestionAnswers;

public class GetQuestionAnswesQueryHandler(
    IApplicationDbContext dbContext,
    IUserService  userService) : IQueryHandler<GetQuestionAnswesQuery, ErrorOr<IEnumerable<AnswerDto>>>
{
    public async Task<ErrorOr<IEnumerable<AnswerDto>>> Handle(GetQuestionAnswesQuery request, CancellationToken cancellationToken)
    {
        var question = await dbContext.Questions.AsNoTracking().Where(q => q.Id == Guid.Parse(request.QuestionId)).FirstOrDefaultAsync();
        if (question is null) return QuestionErrors.QuestionNotFound;
        var answers = await dbContext.Answers.AsNoTracking().Where(a => a.QuestionId == question.Id).ToListAsync(cancellationToken);

        var responseAnswers = new Collection<AnswerDto>();

        foreach(var answer in answers)
        {
            var auther = await userService.GetUserByIdAsync(answer.AutherId.ToString());
            if(auther is null) continue;
            responseAnswers.Add(new AnswerDto
            {
                Id = answer.Id.ToString(),
                Content = answer.Description,
                Score = answer.Score,
                User = auther,
                IsAccepted = answer.IsAccepted,
                PostedAt = answer.PostedAt,
            });
        }

        return responseAnswers;
    }
}
