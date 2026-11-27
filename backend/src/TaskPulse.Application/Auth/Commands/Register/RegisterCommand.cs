using MediatR;
using TaskPulse.Application.Auth.Dtos;

namespace TaskPulse.Application.Auth.Commands.Register;

public record RegisterCommand(
    string Email,
    string Password,
    string FullName,
    string OrganizationName) : IRequest<AuthResponse>;
