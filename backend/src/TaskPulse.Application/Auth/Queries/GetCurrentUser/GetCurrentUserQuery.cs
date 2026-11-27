using MediatR;
using TaskPulse.Application.Auth.Dtos;

namespace TaskPulse.Application.Auth.Queries.GetCurrentUser;

public record GetCurrentUserQuery : IRequest<CurrentUserDto>;
