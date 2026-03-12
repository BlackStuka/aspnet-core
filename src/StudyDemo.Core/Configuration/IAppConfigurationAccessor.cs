using Microsoft.Extensions.Configuration;

namespace StudyDemo.Configuration
{
    public interface IAppConfigurationAccessor
    {
        IConfigurationRoot Configuration { get; }
    }
}
