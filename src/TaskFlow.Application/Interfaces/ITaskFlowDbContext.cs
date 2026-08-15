using Microsoft.EntityFrameworkCore;
using TaskFlow.Domain.Entities;

namespace TaskFlow.Application.Interfaces;

public interface ITaskFlowDbContext
{
    DbSet<Team> Teams { get; }
    DbSet<Project> Projects { get; }
    DbSet<WorkItem> WorkItems { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
