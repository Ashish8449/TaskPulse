using MediatR;

namespace TaskPulse.Application.Auth.Commands.Logout;

public record RevokeTokenCommand(string RefreshToken) : IRequest;
