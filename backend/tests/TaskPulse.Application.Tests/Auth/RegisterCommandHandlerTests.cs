using FluentAssertions;
using Moq;
using TaskPulse.Application.Auth.Commands.Register;
using TaskPulse.Application.Common.Exceptions;
using TaskPulse.Application.Common.Interfaces;
using TaskPulse.Application.Tests.Common;
using TaskPulse.Domain.Entities;
using TaskPulse.Domain.Enums;
using Xunit;

namespace TaskPulse.Application.Tests.Auth;

public class RegisterCommandHandlerTests
{
    [Fact]
    public async Task Handle_ShouldCreateOrganizationAndAdminUser_AndReturnTokens()
    {
        await using var context = TestDbContextFactory.Create();

        var identityService = new Mock<IIdentityService>();
        identityService.Setup(s => s.FindByEmailAsync(It.IsAny<string>()))
            .ReturnsAsync((ApplicationUser?)null);

        identityService
            .Setup(s => s.CreateUserAsync(
                "founder@taskpulse.dev", "Ada Founder", "Str0ngPass!", It.IsAny<Guid>(), Roles.Admin))
            .ReturnsAsync((string email, string fullName, string _, Guid orgId, string _) =>
            {
                var user = new ApplicationUser
                {
                    Id = Guid.NewGuid(),
                    Email = email,
                    UserName = email,
                    FullName = fullName,
                    OrganizationId = orgId,
                };
                return (new IdentityResultDto(true, Array.Empty<string>()), user);
            });

        var jwtService = new Mock<IJwtTokenService>();
        jwtService
            .Setup(s => s.GenerateAccessToken(It.IsAny<ApplicationUser>(), It.IsAny<IEnumerable<string>>()))
            .Returns(new GeneratedToken("fake-access-token", DateTime.UtcNow.AddMinutes(15)));
        jwtService
            .Setup(s => s.GenerateRefreshToken())
            .Returns(("raw-refresh-token", "hashed-refresh-token", DateTime.UtcNow.AddDays(7)));

        var handler = new RegisterCommandHandler(context, identityService.Object, jwtService.Object);

        var command = new RegisterCommand("founder@taskpulse.dev", "Str0ngPass!", "Ada Founder", "Acme Inc");

        var result = await handler.Handle(command, default);

        result.Email.Should().Be("founder@taskpulse.dev");
        result.Roles.Should().ContainSingle().Which.Should().Be(Roles.Admin);
        result.AccessToken.Should().Be("fake-access-token");

        var organization = await context.Organizations.FindAsync(result.OrganizationId);
        organization.Should().NotBeNull();
        organization!.Name.Should().Be("Acme Inc");

        var storedToken = context.RefreshTokens.Single();
        storedToken.TokenHash.Should().Be("hashed-refresh-token");
    }

    [Fact]
    public async Task Handle_ShouldThrow_WhenEmailAlreadyRegistered()
    {
        await using var context = TestDbContextFactory.Create();

        var identityService = new Mock<IIdentityService>();
        identityService.Setup(s => s.FindByEmailAsync(It.IsAny<string>()))
            .ReturnsAsync(new ApplicationUser { Email = "founder@taskpulse.dev" });

        var handler = new RegisterCommandHandler(context, identityService.Object, Mock.Of<IJwtTokenService>());

        var command = new RegisterCommand("founder@taskpulse.dev", "Str0ngPass!", "Ada Founder", "Acme Inc");

        var act = () => handler.Handle(command, default);

        await act.Should().ThrowAsync<IdentityOperationException>();
    }
}
