using MediatR;
using TaskPulse.Application.Auth.Dtos;

namespace TaskPulse.Application.Auth.Commands.Login;

public record LoginCommand(string Email, string Password) : IRequest<AuthResponse>;
