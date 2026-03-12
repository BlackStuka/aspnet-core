using System.Threading.Tasks;
using Abp.Webhooks;

namespace StudyDemo.WebHooks
{
    public interface IWebhookEventAppService
    {
        Task<WebhookEvent> Get(string id);
    }
}
