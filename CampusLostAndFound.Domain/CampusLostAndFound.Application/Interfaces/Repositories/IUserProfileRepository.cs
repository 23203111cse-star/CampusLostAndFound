using CampusLostAndFound.Domain.Entities;

namespace CampusLostAndFound.Application.Interfaces.Repositories;

public interface IUserProfileRepository
{
    Task<AppUser?> GetByIdAsync(string id);
    Task<string?> GetEmailByIdentityIdAsync(string identityUserId);
    Task AddAsync(AppUser user);
    Task SaveChangesAsync();
    Task FixGuidDisplayNamesAsync();
}
