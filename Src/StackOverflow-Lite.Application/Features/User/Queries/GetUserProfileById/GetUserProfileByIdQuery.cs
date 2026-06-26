using Core.Abstraction_Lite.Application.Abstraction.Core;
using ErrorOr;
using StackOverflow_Lite.Application.Features.User.DTOs;

namespace StackOverflow_Lite.Application.Features.User.Queries.GetUserProfileById;

public record GetUserProfileByIdQuery(string id) : IQuery<ErrorOr<UserProfileDto>>;
