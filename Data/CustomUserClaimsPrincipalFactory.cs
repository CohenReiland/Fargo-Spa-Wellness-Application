using FargoSpaCompany.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System.Security.Claims;

namespace FargoSpaCompany.Data
{
    public class CustomUserClaimsPrincipalFactory : UserClaimsPrincipalFactory<ApplicationUser>
    {
        private readonly ApplicationDbContext _context;

        public CustomUserClaimsPrincipalFactory(
            UserManager<ApplicationUser> userManager,
            IOptions<IdentityOptions> optionsAccessor,
            ApplicationDbContext context)
            : base(userManager, optionsAccessor)
        {
            _context = context;
        }

        protected override async Task<ClaimsIdentity> GenerateClaimsAsync(ApplicationUser user)
        {
            var identity = await base.GenerateClaimsAsync(user);

            // Find the linked domain user (could be User or Employee)
            var domainUser = await _context.DomainUsers
                .FirstOrDefaultAsync(u => u.IdentityUserId == user.Id);

            if (domainUser != null)
            {
                // Add role claim so AuthorizeView works
                identity.AddClaim(new Claim(ClaimTypes.Role, domainUser.Role));
                identity.AddClaim(new Claim(ClaimTypes.GivenName, domainUser.First_Name ?? ""));
                identity.AddClaim(new Claim(ClaimTypes.Surname, domainUser.Last_Name ?? ""));
            }

            return identity;
        }
    }
}