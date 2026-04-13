using WebApi.Entities;

namespace WebApi.Services;

public sealed class UserService(AppDbContext db, CacheService cache)
{
    private static string CacheKey(int id) => $"user:{id}";

    public async Task<User?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var cached = await cache.GetAsync<User>(CacheKey(id), ct);
        if (cached is not null)
            return cached;

        var user = await db.Users.FindAsync([id], ct);
        if (user is not null)
            await cache.SetAsync(CacheKey(id), user, TimeSpan.FromMinutes(5), ct);

        return user;
    }
}
