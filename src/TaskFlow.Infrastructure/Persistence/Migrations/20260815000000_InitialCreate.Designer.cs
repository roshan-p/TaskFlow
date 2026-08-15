using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using TaskFlow.Infrastructure.Persistence;

#nullable disable

namespace TaskFlow.Infrastructure.Persistence.Migrations;

[DbContext(typeof(TaskFlowDbContext))]
[Migration("20260815000000_InitialCreate")]
partial class InitialCreate
{
    /// <inheritdoc />
    protected override void BuildTargetModel(ModelBuilder modelBuilder)
    {
#pragma warning disable 612, 618
        modelBuilder.HasAnnotation("ProductVersion", "8.0.11");

        modelBuilder.Entity("TaskFlow.Domain.Entities.Project", b =>
        {
            b.Property<Guid>("Id")
                .ValueGeneratedOnAdd()
                .HasColumnType("TEXT");

            b.Property<DateTime>("CreatedAtUtc")
                .HasColumnType("TEXT");

            b.Property<string>("Description")
                .HasMaxLength(2000)
                .HasColumnType("TEXT");

            b.Property<string>("Name")
                .IsRequired()
                .HasMaxLength(200)
                .HasColumnType("TEXT");

            b.Property<Guid>("TeamId")
                .HasColumnType("TEXT");

            b.HasKey("Id");

            b.HasIndex("TeamId");

            b.ToTable("Projects", (string)null);
        });

        modelBuilder.Entity("TaskFlow.Domain.Entities.Team", b =>
        {
            b.Property<Guid>("Id")
                .ValueGeneratedOnAdd()
                .HasColumnType("TEXT");

            b.Property<DateTime>("CreatedAtUtc")
                .HasColumnType("TEXT");

            b.Property<string>("Name")
                .IsRequired()
                .HasMaxLength(200)
                .HasColumnType("TEXT");

            b.HasKey("Id");

            b.ToTable("Teams", (string)null);
        });

        modelBuilder.Entity("TaskFlow.Domain.Entities.WorkItem", b =>
        {
            b.Property<Guid>("Id")
                .ValueGeneratedOnAdd()
                .HasColumnType("TEXT");

            b.Property<string>("AssigneeEmail")
                .HasMaxLength(320)
                .HasColumnType("TEXT");

            b.Property<DateTime?>("CompletedAtUtc")
                .HasColumnType("TEXT");

            b.Property<DateTime>("CreatedAtUtc")
                .HasColumnType("TEXT");

            b.Property<string>("Description")
                .HasMaxLength(4000)
                .HasColumnType("TEXT");

            b.Property<DateOnly?>("DueDate")
                .HasColumnType("TEXT");

            b.Property<int>("Priority")
                .HasColumnType("INTEGER");

            b.Property<Guid>("ProjectId")
                .HasColumnType("TEXT");

            b.Property<int>("Status")
                .HasColumnType("INTEGER");

            b.Property<string>("Title")
                .IsRequired()
                .HasMaxLength(300)
                .HasColumnType("TEXT");

            b.HasKey("Id");

            b.HasIndex("ProjectId");

            b.ToTable("WorkItems", (string)null);
        });

        modelBuilder.Entity("TaskFlow.Domain.Entities.Project", b =>
        {
            b.HasOne("TaskFlow.Domain.Entities.Team", "Team")
                .WithMany()
                .HasForeignKey("TeamId")
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();

            b.Navigation("Team");
        });

        modelBuilder.Entity("TaskFlow.Domain.Entities.WorkItem", b =>
        {
            b.HasOne("TaskFlow.Domain.Entities.Project", "Project")
                .WithMany()
                .HasForeignKey("ProjectId")
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();

            b.Navigation("Project");
        });
#pragma warning restore 612, 618
    }
}
