using Microsoft.AspNetCore.Identity;

namespace SDBkoll.Infrastructure.Accounts;

/// <summary>
/// A person who can sign in to SDBkoll (decision 0009): a row in the Identity table <c>AspNetUsers</c>.
/// </summary>
/// <remarks>
/// Email, password hash, lockout and the other sign-in data come from ASP.NET Core Identity's
/// <see cref="IdentityUser{TKey}"/>, which Microsoft maintains; SDBkoll writes no password code.
/// The key is a <see cref="Guid"/>, like the rest of the database. The company the user belongs to
/// is added in a later step.
/// </remarks>
public sealed class AppUser : IdentityUser<Guid>
{
}
