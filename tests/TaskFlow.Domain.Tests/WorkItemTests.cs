using FluentAssertions;
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.Enums;
using TaskFlow.Domain.Exceptions;
using TaskFlow.Domain.ValueObjects;

namespace TaskFlow.Domain.Tests;

public class WorkItemStatusTransitionTests
{
    [Fact]
    public void ChangeStatus_FromBacklogToTodo_Succeeds()
    {
        var workItem = CreateWorkItem();

        workItem.ChangeStatus(WorkItemStatus.Todo);

        workItem.Status.Should().Be(WorkItemStatus.Todo);
        workItem.CompletedAtUtc.Should().BeNull();
    }

    [Fact]
    public void ChangeStatus_ToDone_SetsCompletedAtUtc()
    {
        var workItem = CreateWorkItem();
        workItem.ChangeStatus(WorkItemStatus.Todo);
        workItem.ChangeStatus(WorkItemStatus.InProgress);
        workItem.ChangeStatus(WorkItemStatus.InReview);

        workItem.ChangeStatus(WorkItemStatus.Done);

        workItem.Status.Should().Be(WorkItemStatus.Done);
        workItem.CompletedAtUtc.Should().NotBeNull();
    }

    [Fact]
    public void ChangeStatus_FromDoneToTodo_ThrowsDomainException()
    {
        var workItem = CreateWorkItem();
        workItem.ChangeStatus(WorkItemStatus.Todo);
        workItem.ChangeStatus(WorkItemStatus.InProgress);
        workItem.ChangeStatus(WorkItemStatus.InReview);
        workItem.ChangeStatus(WorkItemStatus.Done);

        var act = () => workItem.ChangeStatus(WorkItemStatus.Todo);

        act.Should().Throw<DomainException>()
            .WithMessage("*Cannot transition work item from Done to Todo*");
    }

    [Fact]
    public void ChangeStatus_FromDoneToCancelledThenTodo_Succeeds()
    {
        var workItem = CreateWorkItem();
        workItem.ChangeStatus(WorkItemStatus.Todo);
        workItem.ChangeStatus(WorkItemStatus.InProgress);
        workItem.ChangeStatus(WorkItemStatus.InReview);
        workItem.ChangeStatus(WorkItemStatus.Done);

        workItem.ChangeStatus(WorkItemStatus.Cancelled);
        workItem.ChangeStatus(WorkItemStatus.Todo);

        workItem.Status.Should().Be(WorkItemStatus.Todo);
        workItem.CompletedAtUtc.Should().BeNull();
    }

    [Fact]
    public void Assign_SetsAssigneeEmail()
    {
        var workItem = CreateWorkItem();
        var email = EmailAddress.Create("user@example.com");

        workItem.Assign(email);

        workItem.AssigneeEmail.Should().Be(email);
    }

    [Fact]
    public void UpdateDetails_UpdatesFields()
    {
        var workItem = CreateWorkItem();
        var dueDate = new DateOnly(2026, 3, 1);

        workItem.UpdateDetails("Updated title", "Updated description", WorkItemPriority.Critical, dueDate);

        workItem.Title.Should().Be("Updated title");
        workItem.Description.Should().Be("Updated description");
        workItem.Priority.Should().Be(WorkItemPriority.Critical);
        workItem.DueDate.Should().Be(dueDate);
    }

    private static WorkItem CreateWorkItem() =>
        WorkItem.Create(Guid.NewGuid(), "Test item", "Description", WorkItemPriority.Medium);
}

public class EmailAddressTests
{
    [Theory]
    [InlineData("user@example.com")]
    [InlineData("USER@EXAMPLE.COM")]
    public void Create_WithValidEmail_ReturnsNormalizedValue(string email)
    {
        var address = EmailAddress.Create(email);

        address.Value.Should().Be("user@example.com");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("not-an-email")]
    public void Create_WithInvalidEmail_ThrowsDomainException(string email)
    {
        var act = () => EmailAddress.Create(email);

        act.Should().Throw<DomainException>();
    }
}
