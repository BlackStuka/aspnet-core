using Abp.Modules;
using Abp.Reflection.Extensions;

namespace StudyDemo
{
    public class StudyDemoClientModule : AbpModule
    {
        public override void Initialize()
        {
            IocManager.RegisterAssemblyByConvention(typeof(StudyDemoClientModule).GetAssembly());
        }
    }
}
