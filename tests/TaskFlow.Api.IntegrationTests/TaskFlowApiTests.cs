using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using TaskFlow.Application.DTOs;
using TaskFlow.Domain.Enums;

namespace TaskFlow.Api.IntegrationTests;

public class TaskFlowApiTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;
    private readonly CustomWebApplicationFactory _factory;

    public TaskFlowApiTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task FullFlow_CreateTeamProjectWorkItem_AndChangeStatus()
    {
        await _factory.InitializeDatabaseAsync();

        var teamResponse = await _client.PostAsJsonAsync("/api/teams", new { name = "Integration Team" });
        teamResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        var teamPayload = await teamResponse.Content.ReadFromJsonAsync<CreatedResponse>();
        teamPayload!.Id.Should().NotBe(Guid.Empty);

        var projectResponse = await _client.PostAsJsonAsync(
            $"/api/teams/{teamPayload.Id}/projects",
            new { name = "Integration Project", description = "End-to-end test" });
        projectResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        var projectPayload = await projectResponse.Content.ReadFromJsonAsync<CreatedResponse>();
        projectPayload!.Id.Should().NotBe(Guid.Empty);

        var workItemResponse = await _client.PostAsJsonAsync(
            "/api/workitems",
            new
            {
                projectId = projectPayload.Id,
                title = "Integration work item",
                description = "Test work item",
                priority = WorkItemPriority.High,
                assigneeEmail = "tester@example.com",
                dueDate = "2026-04-01"
            });
        workItemResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        var workItemPayload = await workItemResponse.Content.ReadFromJsonAsync<CreatedResponse>();
        workItemPayload!.Id.Should().NotBe(Guid.Empty);

        var statusResponse = await _client.PatchAsJsonAsync(
            $"/api/workitems/{workItemPayload.Id}/status",
            new { status = WorkItemStatus.Todo });
        statusResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);

        var getResponse = await _client.GetAsync($"/api/workitems/{workItemPayload.Id}");
        getResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var workItem = await getResponse.Content.ReadFromJsonAsync<WorkItemDto>();
        workItem!.Status.Should().Be(WorkItemStatus.Todo.ToString());
        workItem.Title.Should().Be("Integration work item");
    }

    private record CreatedResponse(Guid Id);
}
