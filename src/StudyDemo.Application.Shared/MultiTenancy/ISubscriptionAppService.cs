using System.Threading.Tasks;
using Abp.Application.Services;

namespace StudyDemo.MultiTenancy
{
    public interface ISubscriptionAppService : IApplicationService
    {
        Task DisableRecurringPayments();

        Task EnableRecurringPayments();
    }
}
