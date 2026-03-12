using System.Threading.Tasks;
using StudyDemo.Authorization.Users;

namespace StudyDemo.WebHooks
{
    public interface IAppWebhookPublisher
    {
        Task PublishTestWebhook();
    }
}
