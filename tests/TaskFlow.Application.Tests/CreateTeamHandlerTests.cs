using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using TaskFlow.Application.Interfaces;
using TaskFlow.Application.Teams.Commands.CreateTeam;
using TaskFlow.Domain.Entities;

namespace TaskFlow.Application.Tests;

public class CreateTeamHandlerTests
{
    [Fact]
    public async Task Handle_WithValidName_AddsTeamAndReturnsId()
    {
        var teams = new List<Team>();
        var mockSet = CreateMockDbSet(teams);

        var context = new Mock<ITaskFlowDbContext>();
        context.Setup(c => c.Teams).Returns(mockSet.Object);
        context.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

        var handler = new CreateTeamCommandHandler(context.Object);
        var result = await handler.Handle(new CreateTeamCommand("Platform"), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBe(Guid.Empty);
        teams.Should().ContainSingle(t => t.Name == "Platform");
        context.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    private static Mock<DbSet<T>> CreateMockDbSet<T>(List<T> data) where T : class
    {
        var queryable = data.AsQueryable();
        var mockSet = new Mock<DbSet<T>>();

        mockSet.As<IQueryable<T>>().Setup(m => m.Provider).Returns(queryable.Provider);
        mockSet.As<IQueryable<T>>().Setup(m => m.Expression).Returns(queryable.Expression);
        mockSet.As<IQueryable<T>>().Setup(m => m.ElementType).Returns(queryable.ElementType);
        mockSet.As<IQueryable<T>>().Setup(m => m.GetEnumerator()).Returns(queryable.GetEnumerator());

        mockSet.Setup(m => m.Add(It.IsAny<T>())).Callback<T>(data.Add);

        return mockSet;
    }
}
