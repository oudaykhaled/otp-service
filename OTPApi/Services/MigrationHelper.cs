using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using OTPApi.Data;
using OTPApi.Data.Entities;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace OTPApi.Services
{
    public static class MigrationHelper
    {
        public static async Task InitializeDatabase(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
            var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var defaultAppConfig = scope.ServiceProvider.GetRequiredService<IOptions<DefaultApplicationConfig>>().Value;
            
            logger.LogInformation("Attempting to connect to database and apply migrations");
            
            try
            {
                // Test that the connection works
                if (dbContext.Database.CanConnect())
                {
                    logger.LogInformation("Successfully connected to database");
                    
                    // Apply pending migrations
                    await dbContext.Database.MigrateAsync();
                    logger.LogInformation("Database migrations successfully applied");
                    
                    // Check if the default application ID exists
                    if (!string.IsNullOrEmpty(defaultAppConfig.Id))
                    {
                        var appId = new Guid(defaultAppConfig.Id);
                        var existingApp = await dbContext.ApplicationRefs.FirstOrDefaultAsync(a => a.ApplicationId == appId);
                        
                        if (existingApp == null)
                        {
                            // Create the default application
                            dbContext.ApplicationRefs.Add(new ApplicationRef
                            {
                                ApplicationId = appId,
                                ApplicationName = "Default Application"
                            });
                            
                            await dbContext.SaveChangesAsync();
                            logger.LogInformation($"Created default application with ID: {defaultAppConfig.Id}");
                        }
                        else
                        {
                            logger.LogInformation($"Default application with ID {defaultAppConfig.Id} already exists");
                        }
                    }
                    else
                    {
                        logger.LogWarning("No default application ID configured");
                    }
                }
                else
                {
                    logger.LogError("Failed to connect to database");
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred during database initialization");
            }
        }
    }
} 