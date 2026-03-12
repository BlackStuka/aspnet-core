using System.Threading.Tasks;
using Abp.Application.Services;
using StudyDemo.Configuration.Host.Dto;

namespace StudyDemo.Configuration.Host
{
    public interface IHostSettingsAppService : IApplicationService
    {
        Task<HostSettingsEditDto> GetAllSettings();

        Task UpdateAllSettings(HostSettingsEditDto input);

        Task SendTestEmail(SendTestEmailInput input);
    }
}
