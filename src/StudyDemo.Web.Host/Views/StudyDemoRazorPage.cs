using Abp.AspNetCore.Mvc.Views;

namespace StudyDemo.Web.Views
{
    public abstract class StudyDemoRazorPage<TModel> : AbpRazorPage<TModel>
    {
        protected StudyDemoRazorPage()
        {
            LocalizationSourceName = StudyDemoConsts.LocalizationSourceName;
        }
    }
}
