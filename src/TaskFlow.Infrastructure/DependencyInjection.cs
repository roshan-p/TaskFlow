using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TaskFlow.Application.Interfaces;
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.Enums;
using TaskFlow.Domain.ValueObjects;
using TaskFlow.Infrastructure.Persistence;

namespace TaskFlow.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, Microsoft.Extensions.Configuration.IConfiguration configuration)
    {
        var connectionString = configuration["ConnectionStrings:DefaultConnection"]
            ?? "Data Source=taskflow.db";

        services.AddDbContext<TaskFlowDbContext>(options =>
            options.UseSqlite(connectionString));

        services.AddScoped<ITaskFlowDbContext>(provider => provider.GetRequiredService<TaskFlowDbContext>());

        return services;
    }

    public static async Task MigrateAndSeedAsync(this IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<TaskFlowDbContext>();

        await context.Database.MigrateAsync();

        if (await context.Teams.AnyAsync())
        {
            return;
        }

        var team = Team.Create("Engineering", new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc));
        var project = Project.Create(
            team.Id,
            "TaskFlow MVP",
            "Initial project for TaskFlow demo",
            new DateTime(2026, 1, 2, 0, 0, 0, DateTimeKind.Utc));

        var backlogItem = WorkItem.Create(
            project.Id,
            "Set up CI pipeline",
            "Configure build and test automation",
            WorkItemPriority.High,
            EmailAddress.Create("dev@taskflow.example"),
            new DateOnly(2026, 2, 1),
            new DateTime(2026, 1, 3, 0, 0, 0, DateTimeKind.Utc));

        var inProgressItem = WorkItem.Create(
            project.Id,
            "Design API contracts",
            "Define REST endpoints for teams, projects, and work items",
            WorkItemPriority.Medium,
            assigneeEmail: null,
            dueDate: new DateOnly(2026, 2, 15),
            createdAtUtc: new DateTime(2026, 1, 4, 0, 0, 0, DateTimeKind.Utc));
        inProgressItem.ChangeStatus(WorkItemStatus.Todo);
        inProgressItem.ChangeStatus(WorkItemStatus.InProgress);

        context.Teams.Add(team);
        context.Projects.Add(project);
        context.WorkItems.AddRange(backlogItem, inProgressItem);
        await context.SaveChangesAsync();
    }
}
