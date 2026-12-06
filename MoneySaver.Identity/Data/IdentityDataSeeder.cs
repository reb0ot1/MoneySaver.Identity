using Microsoft.AspNetCore.Identity;
using MoneySaver.Identity.Data.Models;
using MoneySaver.Identity.Enums;
using MoneySaver.System;
using MoneySaver.System.Services;

namespace MoneySaver.Identity.Data
{
    public class IdentityDataSeeder : IDataSeeder
    {
        private readonly UserManager<User> userManager;
        private readonly RoleManager<IdentityRole> roleManager;
        private readonly IConfiguration configuration;
        private readonly ILogger<IdentityDataSeeder> logger;

        public IdentityDataSeeder(
            UserManager<User> userManager,
            RoleManager<IdentityRole> roleManager,
            IConfiguration configuration,
            ILogger<IdentityDataSeeder> logger)
        {
            this.userManager = userManager;
            this.roleManager = roleManager;
            this.configuration = configuration;
            this.logger = logger;
        }

        public void SeedData() => Task.Run(this.SeedDataAsync).GetAwaiter().GetResult();

        private async Task SeedDataAsync()
        {
            var email = this.configuration["AdministratorSeed:Email"];
            var password = this.configuration["AdministratorSeed:Password"];
            if (string.IsNullOrWhiteSpace(email) != string.IsNullOrWhiteSpace(password))
            {
                throw new InvalidOperationException("Administrator seed email and password must both be configured.");
            }

            if (!await this.roleManager.RoleExistsAsync(Constants.AdministratorRoleName))
            {
                EnsureSucceeded(await this.roleManager.CreateAsync(new IdentityRole(Constants.AdministratorRoleName)), "create administrator role");
            }

            if (string.IsNullOrWhiteSpace(email))
            {
                this.logger.LogInformation("Administrator bootstrap is not configured; no administrator account was created.");
                return;
            }

            if ((await this.userManager.GetUsersInRoleAsync(Constants.AdministratorRoleName)).Count != 0)
            {
                this.logger.LogInformation("Administrator bootstrap skipped because an administrator already exists.");
                return;
            }

            if (password.Length < 16 || !password.Any(char.IsUpper) || !password.Any(char.IsLower)
                || !password.Any(char.IsDigit) || !password.Any(c => !char.IsLetterOrDigit(c)))
            {
                throw new InvalidOperationException("Administrator seed password must contain at least 16 characters, with upper and lower case, a digit, and a symbol.");
            }

            if (await this.userManager.FindByEmailAsync(email) != null)
            {
                throw new InvalidOperationException("Administrator bootstrap cannot promote an existing account.");
            }

            var user = new User { UserName = email, Email = email, State = UserState.Active };
            EnsureSucceeded(await this.userManager.CreateAsync(user, password), "create administrator account");
            var roleResult = await this.userManager.AddToRoleAsync(user, Constants.AdministratorRoleName);
            if (!roleResult.Succeeded)
            {
                var deletion = await this.userManager.DeleteAsync(user);
                if (!deletion.Succeeded)
                {
                    throw new InvalidOperationException("Administrator role assignment and cleanup failed; manual account review is required.");
                }
                EnsureSucceeded(roleResult, "assign administrator role");
            }
        }

        private static void EnsureSucceeded(IdentityResult result, string operation)
        {
            if (!result.Succeeded)
            {
                throw new InvalidOperationException($"Failed to {operation}: {string.Join(", ", result.Errors.Select(error => error.Code))}.");
            }
        }
    }
}
