using PriceCompareMVC.Models;
using System.Collections.Concurrent;

namespace PriceCompareMVC.Services
{
    public class PriceComparisonBackgroundService : BackgroundService
    {
        private readonly ILogger<PriceComparisonBackgroundService> _logger;
        private readonly IServiceProvider _services;
        private readonly ConcurrentDictionary<string, SearchJob> _jobs = new();

        public PriceComparisonBackgroundService(
            ILogger<PriceComparisonBackgroundService> logger,
            IServiceProvider services)
        {
            _logger = logger;
            _services = services;
        }

        public string CreateJob(string productQuery, string country)
        {
            var jobId = Guid.NewGuid().ToString();
            _jobs[jobId] = new SearchJob
            {
                Id = jobId,
                ProductQuery = productQuery,
                Country = country,
                Status = "pending",
                CreatedAt = DateTime.UtcNow
            };
            return jobId;
        }

        public SearchJob GetJob(string jobId)
        {
            _jobs.TryGetValue(jobId, out var job);
            return job;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                var pendingJobs = _jobs.Values.Where(j => j.Status == "pending").ToList();

                foreach (var job in pendingJobs)
                {
                    _ = Task.Run(async () => await ProcessJob(job, stoppingToken), stoppingToken);
                }

                await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
            }
        }

        private async Task ProcessJob(SearchJob job, CancellationToken stoppingToken)
        {
            try
            {
                job.Status = "processing";
                job.StartedAt = DateTime.UtcNow;

                using var scope = _services.CreateScope();
                var priceService = scope.ServiceProvider.GetRequiredService<IPriceComparisonService>();

                var result = await priceService.ComparePricesAsync(job.ProductQuery, job.Country);

                job.Result = result;
                job.Status = "completed";
                job.CompletedAt = DateTime.UtcNow;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Job {JobId} failed", job.Id);
                job.Status = "failed";
                job.Error = ex.Message;
                job.CompletedAt = DateTime.UtcNow;
            }
        }
    }

    public class SearchJob
    {
        public string Id { get; set; }
        public string ProductQuery { get; set; }
        public string Country { get; set; }
        public string Status { get; set; } // pending, processing, completed, failed
        public DateTime CreatedAt { get; set; }
        public DateTime? StartedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
        public PriceComparisonResult Result { get; set; }
        public string Error { get; set; }
    }
}