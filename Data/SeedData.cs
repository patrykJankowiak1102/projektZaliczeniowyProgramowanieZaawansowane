using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Projekt.Models.Entities;

namespace Projekt.Data;

public static class SeedData
{
    public static async Task InitializeAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();

        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

        await EnsureRolesAsync(roleManager);
        await EnsureUsersAndEmployeesAsync(userManager, context);
        await EnsureDomainDataAsync(context);
    }

    private static async Task EnsureRolesAsync(RoleManager<IdentityRole> roleManager)
    {
        var roles = new[] { "Admin", "Employee" };

        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }
    }

    private static async Task EnsureUsersAndEmployeesAsync(UserManager<ApplicationUser> userManager, ApplicationDbContext context)
    {
        var users = new[]
        {
            new { Email = "admin@local", Password = "Admin123!", Role = "Admin", FullName = "Administrator" },
            new { Email = "employee1@local", Password = "Employee123!", Role = "Employee", FullName = "Employee One" },
            new { Email = "employee2@local", Password = "Employee123!", Role = "Employee", FullName = "Employee Two" }
        };

        foreach (var seedUser in users)
        {
            var user = await userManager.FindByEmailAsync(seedUser.Email);
            if (user is null)
            {
                user = new ApplicationUser
                {
                    UserName = seedUser.Email,
                    Email = seedUser.Email,
                    EmailConfirmed = true
                };

                var createResult = await userManager.CreateAsync(user, seedUser.Password);
                if (!createResult.Succeeded)
                {
                    throw new InvalidOperationException(string.Join("; ", createResult.Errors.Select(error => error.Description)));
                }
            }

            if (!await userManager.IsInRoleAsync(user, seedUser.Role))
            {
                await userManager.AddToRoleAsync(user, seedUser.Role);
            }

            if (seedUser.Role == "Employee")
            {
                var existingEmployee = await context.Employees.FirstOrDefaultAsync(employee => employee.IdentityUserId == user.Id);
                if (existingEmployee is null)
                {
                    context.Employees.Add(new Employee
                    {
                        FullName = seedUser.FullName,
                        IdentityUserId = user.Id
                    });
                }
            }
        }

        await context.SaveChangesAsync();
    }

    private static async Task EnsureDomainDataAsync(ApplicationDbContext context)
    {
        if (!await context.Senders.AnyAsync())
        {
            context.Senders.AddRange(
                new Sender { Name = "Urząd Miasta", Email = "kontakt@um.local", Phone = "111-222-333", Address = "ul. Główna 1" },
                new Sender { Name = "Firma ABC", Email = "sekretariat@abc.local", Phone = "444-555-666", Address = "ul. Biznesowa 10" },
                new Sender { Name = "Jan Kowalski", Email = "jan.kowalski@local", Phone = "777-888-999", Address = "ul. Leśna 5" }
            );
        }

        if (!await context.Cases.AnyAsync())
        {
            context.Cases.AddRange(
                new Case { Title = "Sprawa rejestracyjna 2026/01", Status = CaseStatus.InProgress, CreatedAt = DateTime.UtcNow.AddDays(-30) },
                new Case { Title = "Sprawa kadrowa 2026/02", Status = CaseStatus.InProgress, CreatedAt = DateTime.UtcNow.AddDays(-20) },
                new Case { Title = "Sprawa zamknięta 2025/12", Status = CaseStatus.Closed, CreatedAt = DateTime.UtcNow.AddDays(-90), ClosedAt = DateTime.UtcNow.AddDays(-10) }
            );
        }

        await context.SaveChangesAsync();

        if (!await context.Documents.AnyAsync())
        {
            var senders = await context.Senders.OrderBy(sender => sender.Id).ToListAsync();
            var cases = await context.Cases.OrderBy(@case => @case.Id).ToListAsync();
            var employees = await context.Employees.OrderBy(employee => employee.Id).ToListAsync();

            context.Documents.AddRange(
                new Document
                {
                    Number = "DOC-2026-0001",
                    Name = "Wniosek o wydanie zaświadczenia",
                    Description = "Dokument złożony osobiście.",
                    ReceivedDate = DateTime.UtcNow.AddDays(-7),
                    SenderId = senders[0].Id,
                    CaseId = cases[0].Id,
                    AssignedEmployeeId = employees.ElementAtOrDefault(0)?.Id,
                    IsResolved = false,
                    CreatedAt = DateTime.UtcNow.AddDays(-7),
                    UpdatedAt = DateTime.UtcNow.AddDays(-7)
                },
                new Document
                {
                    Number = "DOC-2026-0002",
                    Name = "Uzupełnienie dokumentacji",
                    Description = "Uzupełniona dokumentacja sprawy kadrowej.",
                    ReceivedDate = DateTime.UtcNow.AddDays(-5),
                    SenderId = senders[1].Id,
                    CaseId = cases[1].Id,
                    AssignedEmployeeId = employees.ElementAtOrDefault(1)?.Id,
                    IsResolved = true,
                    ResolvedDate = DateTime.UtcNow.AddDays(-2),
                    CreatedAt = DateTime.UtcNow.AddDays(-5),
                    UpdatedAt = DateTime.UtcNow.AddDays(-2)
                },
                new Document
                {
                    Number = "DOC-2026-0003",
                    Name = "Zapytanie obywatela",
                    Description = "Zapytanie przesłane elektronicznie.",
                    ReceivedDate = DateTime.UtcNow.AddDays(-3),
                    SenderId = senders[2].Id,
                    CaseId = cases[0].Id,
                    IsResolved = false,
                    CreatedAt = DateTime.UtcNow.AddDays(-3),
                    UpdatedAt = DateTime.UtcNow.AddDays(-3)
                }
            );

            await context.SaveChangesAsync();
        }
    }
}
