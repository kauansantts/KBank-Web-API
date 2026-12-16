using KBank_Web_API.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Moq;

namespace KBank.Tests.Helpers
{
    public class UserManagerMockHelper //criar e preparar um Mock do UserManager, escondendo toda configuração interna do Identity.
    {
        public Mock<UserManager<ApplicationUser>> Criar()
        {
            var userStoreMock = new Mock<IUserStore<ApplicationUser>>();
            var optionsUserManager = Options.Create(new IdentityOptions());
            var passwordHash = new PasswordHasher<ApplicationUser>();
            var userValidator = Array.Empty<IUserValidator<ApplicationUser>>();
            var passwordValidation = Array.Empty<IPasswordValidator<ApplicationUser>>();
            var lookupNormalize = new UpperInvariantLookupNormalizer();
            var identityErros = new IdentityErrorDescriber();
            var serviceProvider = Mock.Of<IServiceProvider>();
            var logger = NullLogger<UserManager<ApplicationUser>>.Instance;

            return new Mock<UserManager<ApplicationUser>>(userStoreMock.Object, optionsUserManager, passwordHash, userValidator, passwordValidation, lookupNormalize, identityErros, serviceProvider, logger);
        }
    }
}
