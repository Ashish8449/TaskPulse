using MediatR;
using TaskPulse.Application.Auth.Dtos;

namespace TaskPulse.Application.Auth.Commands.RefreshToken;

public record RefreshTokenCommand(string RefreshToken) : IRequest<AuthResponse>;
