using ErrorOr;
using Microsoft.EntityFrameworkCore;
using StackOverflow_Lite.Application.Contracts;
using StackOverflow_Lite.Application.Core.Abstraction;
using StackOverflow_Lite.Application.Features.Answers.DTOs;
using StackOverflow_Lite.Application.Features.Auth;
using System.Collections.ObjectModel;

namespace StackOverflow_Lite.Application.Features.Answers.Queries.GetUserAnswers;

/// <summary>
/// QueryHandler for fetching all the answers posted by the logged in user
/// </summary>
/// <param name="dbContext"></param>
/// <param name="userService"></param>
public class GetUserAnswersQueryHandler(
    IApplicationDbContext dbContext,
    IUserService userService) : IQueryHandler<GetUserAnswersQuery, ErrorOr<IEnumerable<AnswerDto>>>
{
    public async Task<ErrorOr<IEnumerable<AnswerDto>>> Handle(GetUserAnswersQuery request, CancellationToken cancellationToken)
    {
        var user = await userService.GetloginUserAsync();
        if (user is null) return AuthErrors.UnauthorizedError;

        var answers = await dbContext.Answers
                                     .AsNoTracking()
                                     .Where(a => a.AutherId == user.Id)
                                     .ToListAsync(cancellationToken);

        var responseAnswers = new Collection<AnswerDto>();

        foreach (var answer in answers)
        {
            responseAnswers.Add(new AnswerDto(
                answer.Id.ToString(),
                answer.Description,
                answer.IsAccepted,
                user,
                answer.PostedAt,
                answer.Score));
        }

        return responseAnswers;
    }
}
