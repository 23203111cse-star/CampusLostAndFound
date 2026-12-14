using Microsoft.AspNetCore.Identity;

namespace CampusLostAndFound.Infrastructure.Identity;

public class ApplicationUser : IdentityUser
{
    public string DisplayName { get; set; } = string.Empty;
}
