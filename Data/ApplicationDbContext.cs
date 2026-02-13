using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Projekt.Models.Entities;

namespace Projekt.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Document> Documents => Set<Document>();
    public DbSet<Case> Cases => Set<Case>();
    public DbSet<Sender> Senders => Set<Sender>();
    public DbSet<Employee> Employees => Set<Employee>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Document>()
            .HasIndex(document => document.Number)
            .IsUnique();

        builder.Entity<Document>()
            .HasOne(document => document.Case)
            .WithMany(@case => @case.Documents)
            .HasForeignKey(document => document.CaseId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Document>()
            .HasOne(document => document.Sender)
            .WithMany(sender => sender.Documents)
            .HasForeignKey(document => document.SenderId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Document>()
            .HasOne(document => document.AssignedEmployee)
            .WithMany(employee => employee.AssignedDocuments)
            .HasForeignKey(document => document.AssignedEmployeeId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.Entity<Employee>()
            .HasIndex(employee => employee.IdentityUserId)
            .IsUnique();

        builder.Entity<Employee>()
            .HasOne(employee => employee.IdentityUser)
            .WithMany()
            .HasForeignKey(employee => employee.IdentityUserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
