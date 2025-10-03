using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using OTPApi.Data;

namespace OTPApi.Data.Configuration
{
    public static class PrepareDatabase
    {
        public static void Prepare(IServiceProvider serviceProvider)
        {
            using (var serviceScope = serviceProvider.CreateScope())
            {
                SeedData(serviceScope.ServiceProvider.GetRequiredService<ApplicationDbContext>());
            }
        }

        public static void SeedData(ApplicationDbContext context)
        {
            context.Database.Migrate();
        }
    }
}
