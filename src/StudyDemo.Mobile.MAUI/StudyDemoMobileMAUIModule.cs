using Abp.AutoMapper;
using Abp.Configuration.Startup;
using Abp.Modules;
using Abp.Reflection.Extensions;
using StudyDemo.ApiClient;
using StudyDemo.Mobile.MAUI.Core.ApiClient;

namespace StudyDemo
{
    [DependsOn(typeof(StudyDemoClientModule), typeof(AbpAutoMapperModule))]

    public class StudyDemoMobileMAUIModule : AbpModule
    {
        public override void PreInitialize()
        {
            Configuration.Localization.IsEnabled = false;
            Configuration.BackgroundJobs.IsJobExecutionEnabled = false;

            Configuration.ReplaceService<IApplicationContext, MAUIApplicationContext>();
        }

        public override void Initialize()
        {
            IocManager.RegisterAssemblyByConvention(typeof(StudyDemoMobileMAUIModule).GetAssembly());
        }
    }
}