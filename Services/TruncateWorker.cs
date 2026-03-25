using Microsoft.EntityFrameworkCore;
using MyEmailApi.Context;
namespace MyEmailApi.Services
{


    public class TruncateWorker : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;

        public TruncateWorker(IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using var scope = _scopeFactory.CreateScope();
                    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();


                    await db.Database.ExecuteSqlRawAsync("SELECT truncate_table_if_needed(@p0, @p1);",
                                                         new object[] { "users", 4 });
                }
                catch (Exception ex)
                {
                   
                    Console.WriteLine($"Error: {ex.Message}");
                }

                // ⏱ Run daily (function handles interval logic)
                await Task.Delay(TimeSpan.FromDays(1), stoppingToken);
            }
        }
    }
}
