using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskPulse.Application.Users.Commands.InviteUser;
using TaskPulse.Application.Users.Dtos;
using TaskPulse.Application.Users.Queries.GetOrganizationUsers;
using TaskPulse.Domain.Enums;

namespace TaskPulse.Api.Controllers;

public record InviteUserRequest(string Email, string FullName);

[ApiController]
[Authorize]
[Route("api/users")]
public class UsersController : ControllerBase
{
    private readonly ISender _sender;

    public UsersController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    public async Task<ActionResult<List<UserDto>>> GetAll(CancellationToken ct) =>
        Ok(await _sender.Send(new GetOrganizationUsersQuery(), ct));

    [HttpPost("invite")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<InviteUserResult>> Invite(InviteUserRequest request, CancellationToken ct) =>
        Ok(await _sender.Send(new InviteUserCommand(request.Email, request.FullName), ct));
}
