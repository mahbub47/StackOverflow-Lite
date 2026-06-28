using ErrorOr;
using Microsoft.EntityFrameworkCore;
using StackOverflow_Lite.Application.Contracts;
using StackOverflow_Lite.Application.Core.Abstraction;
using StackOverflow_Lite.Application.Features.Answers.DTOs;
using StackOverflow_Lite.Application.Features.Auth;
using System.Collections.ObjectModel;

namespace StackOverflow_Lite.Application.Features.Answers.Queries.GetUserAnswers;

public class GetUserAnswersQueryHandler(
    IApplicationDbContext dbContext,
    IUserService userService) : IQueryHandler<GetUserAnswersQuery, ErrorOr<IEnumerable<AnswerDto>>>
{
    public async Task<ErrorOr<IEnumerable<AnswerDto>>> Handle(GetUserAnswersQuery request, CancellationToken cancellationToken)
    {
        var user = await userService.GetloginUserAsync();
        if (user is null) return AuthErrors.UnauthorizedError;

        var answers = await dbContext.Answers.AsNoTracking().Where(a => a.AutherId == user.Id).ToListAsync();

        var responseAnswers = new Collection<AnswerDto>();

        foreach (var answer in answers)
        {
            responseAnswers.Add(new AnswerDto
            {
                Id = answer.Id.ToString(),
                Content = answer.Description,
                Score = answer.Score,
                IsAccepted = answer.IsAccepted,
                User = user,
                PostedAt = answer.PostedAt
            });
        }

        return responseAnswers;
    }
}
