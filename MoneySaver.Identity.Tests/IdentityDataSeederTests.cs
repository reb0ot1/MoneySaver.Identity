using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MoneySaver.Identity.Data;
using MoneySaver.Identity.Data.Models;
using MoneySaver.Identity.Enums;
using MoneySaver.System;
using Xunit;

namespace MoneySaver.Identity.Tests;

public class IdentityDataSeederTests
{
    private static ServiceProvider CreateProvider(string? email = null, string? password = null)
    {
        var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["AdministratorSeed:Email"] = email,
            ["AdministratorSeed:Password"] = password
        }).Build();
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddSingleton<IConfiguration>(configuration);
        services.AddDbContext<IdentityDbContext>(options => options.UseInMemoryDatabase(Guid.NewGuid().ToString()));
        services.AddIdentity<User, IdentityRole>().AddEntityFrameworkStores<IdentityDbContext>();
        services.AddTransient<IdentityDataSeeder>();
        return services.BuildServiceProvider();
    }

    [Fact]
    public async Task WithoutConfigurationCreatesRoleButNoAdministrator()
    {
        using var provider = CreateProvider();
        using var scope = provider.CreateScope();
        scope.ServiceProvider.GetRequiredService<IdentityDataSeeder>().SeedData();
        var roles = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<User>>();
        Assert.True(await roles.RoleExistsAsync(Constants.AdministratorRoleName));
        Assert.Empty(await users.GetUsersInRoleAsync(Constants.AdministratorRoleName));
        Assert.Empty(users.Users);
    }

    [Fact]
    public async Task ExplicitBootstrapCreatesActiveAdminAndIsIdempotent()
    {
        const string email = "bootstrap@example.test";
        const string password = "Strong!Bootstrap123";
        using var provider = CreateProvider(email, password);
        using var scope = provider.CreateScope();
        var seeder = scope.ServiceProvider.GetRequiredService<IdentityDataSeeder>();
        seeder.SeedData();
        seeder.SeedData();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<User>>();
        var admin = Assert.Single(await users.GetUsersInRoleAsync(Constants.AdministratorRoleName));
        Assert.Equal(UserState.Active, admin.State);
        Assert.True(await users.CheckPasswordAsync(admin, password));
    }

    [Fact]
    public async Task ExistingUserIsNeverPromoted()
    {
        const string email = "existing@example.test";
        using var provider = CreateProvider(email, "Strong!Bootstrap123");
        using var scope = provider.CreateScope();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<User>>();
        Assert.True((await users.CreateAsync(new User { UserName = email, Email = email })).Succeeded);
        Assert.Throws<InvalidOperationException>(() => scope.ServiceProvider.GetRequiredService<IdentityDataSeeder>().SeedData());
        Assert.Empty(await users.GetUsersInRoleAsync(Constants.AdministratorRoleName));
    }

    [Theory]
    [InlineData("bootstrap@example.test", null)]
    [InlineData("bootstrap@example.test", "weak")]
    public void IncompleteOrWeakConfigurationFails(string? email, string? password)
    {
        using var provider = CreateProvider(email, password);
        using var scope = provider.CreateScope();
        Assert.Throws<InvalidOperationException>(() => scope.ServiceProvider.GetRequiredService<IdentityDataSeeder>().SeedData());
    }
}
