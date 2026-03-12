using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using StudyDemo.EntityFrameworkCore;

namespace StudyDemo.HealthChecks
{
    public class StudyDemoDbContextHealthCheck : IHealthCheck
    {
        private readonly DatabaseCheckHelper _checkHelper;

        public StudyDemoDbContextHealthCheck(DatabaseCheckHelper checkHelper)
        {
            _checkHelper = checkHelper;
        }

        public Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = new CancellationToken())
        {
            if (_checkHelper.Exist("db"))
            {
                return Task.FromResult(HealthCheckResult.Healthy("StudyDemoDbContext connected to database."));
            }

            return Task.FromResult(HealthCheckResult.Unhealthy("StudyDemoDbContext could not connect to database"));
        }
    }
}
