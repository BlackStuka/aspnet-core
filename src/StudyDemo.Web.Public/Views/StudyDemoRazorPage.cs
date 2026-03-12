using Abp.AspNetCore.Mvc.Views;
using Abp.Runtime.Session;
using Microsoft.AspNetCore.Mvc.Razor.Internal;

namespace StudyDemo.Web.Public.Views
{
    public abstract class StudyDemoRazorPage<TModel> : AbpRazorPage<TModel>
    {
        [RazorInject]
        public IAbpSession AbpSession { get; set; }

        protected StudyDemoRazorPage()
        {
            LocalizationSourceName = StudyDemoConsts.LocalizationSourceName;
        }
    }
}
