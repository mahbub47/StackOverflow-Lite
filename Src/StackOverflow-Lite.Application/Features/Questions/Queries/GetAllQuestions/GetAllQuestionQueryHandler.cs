using ErrorOr;
using Microsoft.EntityFrameworkCore;
using StackOverflow_Lite.Application.Contracts;
using StackOverflow_Lite.Application.Core.Abstraction;
using StackOverflow_Lite.Application.Features.Questions.DTOs;
using StackOverflow_Lite.Application.Features.Questions.Queries.GetAllQuestions;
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
            responseQuestions.Add(new QuestionDto(
                question.Id.ToString(), 
                question.Title, 
                question.Description, 
                user.UserName, 
                question.Score, 
                question.Answers.Count));
        }

        return responseQuestions;
    }
}
