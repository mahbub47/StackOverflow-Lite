using FluentValidation;

namespace StackOverflow_Lite.Application.Features.Questions.Queries.GetQuestionsByTags;

/// <summary>
/// validator for the GetQuestionByTagsQuery
/// </summary>
public class GetQuestionByTagsQueryValidator : AbstractValidator<GetQuestionByTagsQuery>
{
    public GetQuestionByTagsQueryValidator()
    {
        RuleFor(x => x.Tags).NotEmpty().NotNull();
    }
}
