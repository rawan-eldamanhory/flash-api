using Application.IdentityModels;
using Domain.Entities;
using Domain.Entities.IdentityEntities;
using Microsoft.AspNetCore.Identity;
using Persistence.Context;
using System.Text.Json;

namespace Persistence.Data
{
    public class FlashProjectDbContextSeed
    {
        public static async Task SeedDemoUserAndRoles(FlashProjectDBContext context, UserManager<ApplicationUser> _userManager)
        {
            if (!context.Roles.Any())
            {
                var rolesData = File.ReadAllText("../Persistence/DataSeeding/Roles.json");
                var roles = JsonSerializer.Deserialize<List<IdentityRole>>(rolesData);
                context.Roles.AddRange(roles);
            }

            if (!context.Users.Any())
            {
                var usersData = File.ReadAllText("../Persistence/DataSeeding/Users.json");
                var users = JsonSerializer.Deserialize<List<ApplicationUser>>(usersData);
                context.Users.AddRange(users);
            }

            if (context.ChangeTracker.HasChanges())
                await context.SaveChangesAsync();

            var user = context.Users.FirstOrDefault(u => u.UserName == "string");
            await _userManager.AddToRoleAsync(user, "Admin");
        }
    }
}