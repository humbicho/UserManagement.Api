using UserManagement.Api.Entities;

namespace UserManagement.Api.Data.Seed;

public static class RoleSeeder
{
    public static void SeedRoles(AppDbContext context)
    {
        if (context.Roles.Any())
        {
            return;
        }

        context.Roles.AddRange(
            new Role { Name = "Admin" },
            new Role { Name = "Viewer" },
            new Role { Name = "Auditor" });

        context.SaveChanges();
    }
}