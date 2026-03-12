using Abp.Auditing;
using StudyDemo.Configuration.Dto;

namespace StudyDemo.Configuration.Tenants.Dto
{
    public class TenantEmailSettingsEditDto : EmailSettingsEditDto
    {
        public bool UseHostDefaultEmailSettings { get; set; }
    }
}