using Abp.Application.Services;
using StudyDemo.Dto;
using StudyDemo.Logging.Dto;

namespace StudyDemo.Logging
{
    public interface IWebLogAppService : IApplicationService
    {
        GetLatestWebLogsOutput GetLatestWebLogs();

        FileDto DownloadWebLogs();
    }
}
