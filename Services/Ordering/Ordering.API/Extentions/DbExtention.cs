using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Polly;
using System;

namespace Ordering.API.Extentions
{
    public static class DbExtention
    {
        public static IHost MigrateDatabase<TContext>(this IHost host, Action<TContext, IServiceProvider> Seeder)
            where TContext : DbContext
        {
            using (var scope = host.Services.CreateScope())
            {
                var services = scope.ServiceProvider;
                var context = services.GetService<TContext>();
                var logger = services.GetRequiredService<ILogger<TContext>>();
                try
                {
                    logger.LogInformation($"Start db Migrate :{typeof(TContext).Name}");
                    var retry = Policy.Handle<SqlException>()
                        .WaitAndRetry(
                           retryCount: 5,
                           sleepDurationProvider: retryAttempts => TimeSpan.FromSeconds(Math.Pow(2, retryAttempts)),
                           onRetry: (exception, span, count) =>
                           {
                               logger.LogInformation($"{exception.Message}");
                               logger.LogInformation($" retry because of {exception}  {span}");
                           }
                        );
                    retry.Execute(() => CallSeeder(Seeder, context, services));
                    logger.LogInformation($"Finished db Migrate :{typeof(TContext).Name}");
                }
                catch (Exception ex)
                {
                    logger.LogInformation($"an error occured while Migrate database :{typeof(TContext).Name}");
                }
            }
            return host;
        }

        private static void CallSeeder<TContext>(Action<TContext, IServiceProvider> seeder, TContext? context, IServiceProvider services) where TContext : DbContext
        {
            context.Database.Migrate();
            seeder(context, services);
        }
    }
}
