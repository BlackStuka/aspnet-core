using Abp.Modules;
using Abp.Reflection.Extensions;

namespace StudyDemo
{
    public class StudyDemoCoreSharedModule : AbpModule
    {
        public override void Initialize()
        {
            IocManager.RegisterAssemblyByConvention(typeof(StudyDemoCoreSharedModule).GetAssembly());
        }
    }
}