using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence;

public class ApplicationDbContextInitialiser(ApplicationDbContext dbContext)
{
    public async Task InitialiseAsync()
    {
        await dbContext.Database.MigrateAsync();
    }
}