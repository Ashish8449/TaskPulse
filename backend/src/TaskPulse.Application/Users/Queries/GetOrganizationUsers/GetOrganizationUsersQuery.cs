using MediatR;
using TaskPulse.Application.Users.Dtos;

namespace TaskPulse.Application.Users.Queries.GetOrganizationUsers;

public record GetOrganizationUsersQuery : IRequest<List<UserDto>>;
