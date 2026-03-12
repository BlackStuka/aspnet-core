using Abp.Domain.Services;

namespace StudyDemo
{
    public abstract class StudyDemoDomainServiceBase : DomainService
    {
        /* Add your common members for all your domain services. */

        protected StudyDemoDomainServiceBase()
        {
            LocalizationSourceName = StudyDemoConsts.LocalizationSourceName;
        }
    }
}
