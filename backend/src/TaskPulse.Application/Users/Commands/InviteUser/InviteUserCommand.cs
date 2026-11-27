using MediatR;
using TaskPulse.Application.Users.Dtos;

namespace TaskPulse.Application.Users.Commands.InviteUser;

public record InviteUserResult(UserDto User, string TemporaryPassword);

public record InviteUserCommand(string Email, string FullName) : IRequest<InviteUserResult>;
