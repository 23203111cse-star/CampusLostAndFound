using CampusLostAndFound.Application.Interfaces.Repositories;
using CampusLostAndFound.Domain.Entities;
using CampusLostAndFound.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CampusLostAndFound.Infrastructure.Repositories;

public class UserProfileRepository : IUserProfileRepository
{
    private readonly LostAndFoundDbContext _dbContext;

    public UserProfileRepository(LostAndFoundDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<AppUser?> GetByIdAsync(string id)
    {
        return await _dbContext.AppUsers.FirstOrDefaultAsync(u => u.Id == id);
    }

    /// <summary>
    /// Looks up the real email from AspNetUsers to use as a human-readable DisplayName.
    /// </summary>
    public async Task<string?> GetEmailByIdentityIdAsync(string identityUserId)
    {
        var conn = _dbContext.Database.GetDbConnection();
        var wasOpen = conn.State == System.Data.ConnectionState.Open;
        if (!wasOpen) await conn.OpenAsync();
        try
        {
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT Email FROM AspNetUsers WHERE Id = @id LIMIT 1";
            var param = cmd.CreateParameter();
            param.ParameterName = "@id";
            param.Value = identityUserId;
            cmd.Parameters.Add(param);
            var result = await cmd.ExecuteScalarAsync();
            return result as string;
        }
        finally
        {
            if (!wasOpen) await conn.CloseAsync();
        }
    }

    /// <summary>
    /// Fixes existing AppUser records where DisplayName is a GUID (from old EnsureUserAsync).
    /// Updates them to use the real email from AspNetUsers.
    /// </summary>
    public async Task FixGuidDisplayNamesAsync()
    {
        var conn = _dbContext.Database.GetDbConnection();
        var wasOpen = conn.State == System.Data.ConnectionState.Open;
        if (!wasOpen) await conn.OpenAsync();
        try
        {
            using var cmd = conn.CreateCommand();
            // Update AppUsers where DisplayName looks like a GUID (36 chars with dashes)
            cmd.CommandText = @"
                UPDATE AppUsers
                SET DisplayName = (
                    SELECT COALESCE(Email, AppUsers.Id)
                    FROM AspNetUsers
                    WHERE UPPER(AspNetUsers.Id) = UPPER(AppUsers.Id)
                )
                WHERE LENGTH(DisplayName) = 36 AND DisplayName LIKE '%-%-%-%-%'";
            await cmd.ExecuteNonQueryAsync();
        }
        finally
        {
            if (!wasOpen) await conn.CloseAsync();
        }
    }

    public async Task AddAsync(AppUser user)
    {
        await _dbContext.AppUsers.AddAsync(user);
    }

    public async Task SaveChangesAsync()
    {
        await _dbContext.SaveChangesAsync();
    }
}
