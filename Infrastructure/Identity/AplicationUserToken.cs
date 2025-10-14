using Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using SixLabors.ImageSharp;

namespace Infrastructure.Identity;

public class ApplicationUserToken : IdentityUserToken<Guid>, IToken
{
    public DateTime Expiry { get; set; }
}