using Abp.AspNetCore.Mvc.ViewComponents;

namespace StudyDemo.Web.Public.Views
{
    public abstract class StudyDemoViewComponent : AbpViewComponent
    {
        protected StudyDemoViewComponent()
        {
            LocalizationSourceName = StudyDemoConsts.LocalizationSourceName;
        }
    }
}