using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NSubstitute;
using Zwemclub.Models;
using Zwemclub.Services.GebruikerVerwijderService;

namespace ZwemclubTests.UnitTests;

[TestClass]
public class GebruikerVerwijderServiceTests
{
    [TestMethod]
    public async Task VerwijderGebruikerAsync_AnonimiseertGegevensEnDeactiveert()
    {
        var gebruiker = new CustomUser
        {
            Id = "u-1",
            UserName = "jan@zwemclub.be",
            Email = "jan@zwemclub.be",
            Voornaam = "Jan",
            Naam = "Janssens",
            IsActief = true,
            IsVerwijderd = false
        };

var store = new TestUserRoleStore(["Zwemmer"]);
var userManager = CreateUserManager(store);


        var env = Substitute.For<IWebHostEnvironment>();
        env.WebRootPath.Returns(Path.GetTempPath());

        var sut = new GebruikerVerwijderService(userManager, env);

        var result = await sut.VerwijderGebruikerAsync(gebruiker);

        Assert.IsTrue(result.Succeeded);
        Assert.AreEqual("<<Verwijderd>>", gebruiker.Voornaam);
        Assert.AreEqual("deleted_u-1@deleted.local", gebruiker.Email);
        Assert.IsFalse(gebruiker.IsActief);
        Assert.IsTrue(gebruiker.IsVerwijderd);
    }

    private static UserManager<CustomUser> CreateUserManager(IUserStore<CustomUser> store) =>
        new(
            store,
            Microsoft.Extensions.Options.Options.Create(new IdentityOptions()),
            new PasswordHasher<CustomUser>(),
            [],
            [],
            new UpperInvariantLookupNormalizer(),
            new IdentityErrorDescriber(),
            Substitute.For<IServiceProvider>(),
            NullLogger<UserManager<CustomUser>>.Instance);

    private sealed class TestUserRoleStore(IList<string> initialRoles)
        : IUserStore<CustomUser>, IUserRoleStore<CustomUser>
    {
        private readonly List<string> _roles = [.. initialRoles];

        public Task<IList<string>> GetRolesAsync(CustomUser user, CancellationToken cancellationToken)
            => Task.FromResult<IList<string>>([.. _roles]);

        public Task<bool> IsInRoleAsync(CustomUser user, string normalizedRoleName, CancellationToken cancellationToken)
            => Task.FromResult(_roles.Any(r => string.Equals(r, normalizedRoleName, StringComparison.OrdinalIgnoreCase)));

        public Task AddToRoleAsync(CustomUser user, string normalizedRoleName, CancellationToken cancellationToken)
        {
            if (!_roles.Contains(normalizedRoleName, StringComparer.OrdinalIgnoreCase))
                _roles.Add(normalizedRoleName);
            return Task.CompletedTask;
        }

        public Task RemoveFromRoleAsync(CustomUser user, string normalizedRoleName, CancellationToken cancellationToken)
        {
            _roles.RemoveAll(r => string.Equals(r, normalizedRoleName, StringComparison.OrdinalIgnoreCase));
            return Task.CompletedTask;
        }

        public Task<IList<CustomUser>> GetUsersInRoleAsync(string normalizedRoleName, CancellationToken cancellationToken)
            => Task.FromResult<IList<CustomUser>>([]);

        public Task<IdentityResult> CreateAsync(CustomUser user, CancellationToken cancellationToken)
            => Task.FromResult(IdentityResult.Success);

        public Task<IdentityResult> UpdateAsync(CustomUser user, CancellationToken cancellationToken)
            => Task.FromResult(IdentityResult.Success);

        public Task<IdentityResult> DeleteAsync(CustomUser user, CancellationToken cancellationToken)
            => Task.FromResult(IdentityResult.Success);

        public Task<CustomUser?> FindByIdAsync(string userId, CancellationToken cancellationToken)
            => Task.FromResult<CustomUser?>(null);

        public Task<CustomUser?> FindByNameAsync(string normalizedUserName, CancellationToken cancellationToken)
            => Task.FromResult<CustomUser?>(null);

        public Task<string> GetUserIdAsync(CustomUser user, CancellationToken cancellationToken)
            => Task.FromResult(user.Id);

        public Task<string?> GetUserNameAsync(CustomUser user, CancellationToken cancellationToken)
            => Task.FromResult(user.UserName);

        public Task SetUserNameAsync(CustomUser user, string? userName, CancellationToken cancellationToken)
        {
            user.UserName = userName;
            return Task.CompletedTask;
        }

        public Task<string?> GetNormalizedUserNameAsync(CustomUser user, CancellationToken cancellationToken)
            => Task.FromResult(user.UserName?.ToUpperInvariant());

        public Task SetNormalizedUserNameAsync(CustomUser user, string? normalizedName, CancellationToken cancellationToken)
            => Task.CompletedTask;

        public void Dispose() { }
    }
}
