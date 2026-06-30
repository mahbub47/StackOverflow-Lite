using ErrorOr;
using Microsoft.EntityFrameworkCore;
using StackOverflow_Lite.Application.Contracts;
using StackOverflow_Lite.Application.Core.Abstraction;
using StackOverflow_Lite.Application.Features.Questions.DTOs;
using StackOverflow_Lite.Application.Features.User;
using StackOverflow_Lite.Domain.Entities;

namespace StackOverflow_Lite.Application.Features.Questions.Commands.PostQuestion;

/// <summary>
/// Command handler for posting a question
/// </summary>
/// <param name="userService"></param>
/// <param name="dbContext"></param>
public class PostQuestionCommandHandler(
    IUserService userService, 
    IApplicationDbContext dbContext)
    : ICommandHandler<PostQuestionCommand, ErrorOr<CreateQuestionResponseDto>>
{
    public async Task<ErrorOr<CreateQuestionResponseDto>> Handle(PostQuestionCommand request, CancellationToken cancellationToken)
    {
        var user = await userService.GetloginUserAsync();
        if (user is null) return UserErrors.UserNotFound;

        var question = new Question
        {
            Title = request.Title,
            Description = request.Description,
            AutherId = user.Id,
            PostedAt = DateTime.UtcNow,
        };

        await dbContext.Questions.AddAsync(question);

        await QuestionTagResolver(request.Tags, question.Id, cancellationToken);

        return new CreateQuestionResponseDto(
            question.Id.ToString(), 
            question.Title, 
            question.Description, 
            user.Id.ToString(), 
            question.PostedAt);
    }

    private async Task QuestionTagResolver(List<string> tags, Guid questionId, CancellationToken cancellationToken = default)
    {
        foreach (var tag in tags)
        {
            var existingTag = await dbContext.Tags
                                             .Where(t => t.Name == tag)
                                             .FirstOrDefaultAsync(cancellationToken);
            if (existingTag == null)
            {
                var newTag = new Tag
                {
                    Name = tag
                };
                await dbContext.Tags.AddAsync(newTag);
                var newquestionTag = new QuestionTag
                {
                    QuestionId = questionId,
                    TagId = newTag.Id
                };
                await dbContext.QuestionTags.AddAsync(newquestionTag);
                continue;
            }
            var questionTag = new QuestionTag
            {
                QuestionId = questionId,
                TagId = existingTag.Id
            };
            await dbContext.QuestionTags.AddAsync(questionTag);
        }

    }
}
