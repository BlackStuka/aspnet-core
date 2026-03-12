using Abp.Modules;
using Abp.Reflection.Extensions;

namespace StudyDemo
{
    [DependsOn(typeof(StudyDemoCoreSharedModule))]
    public class StudyDemoApplicationSharedModule : AbpModule
    {
        public override void Initialize()
        {
            IocManager.RegisterAssemblyByConvention(typeof(StudyDemoApplicationSharedModule).GetAssembly());
        }
    }
}