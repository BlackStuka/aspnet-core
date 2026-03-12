using Abp.AutoMapper;
using Abp.Modules;
using Abp.Reflection.Extensions;

namespace StudyDemo.Startup
{
    [DependsOn(typeof(StudyDemoCoreModule))]
    public class StudyDemoGraphQLModule : AbpModule
    {
        public override void Initialize()
        {
            IocManager.RegisterAssemblyByConvention(typeof(StudyDemoGraphQLModule).GetAssembly());
        }

        public override void PreInitialize()
        {
            base.PreInitialize();

            //Adding custom AutoMapper configuration
            Configuration.Modules.AbpAutoMapper().Configurators.Add(CustomDtoMapper.CreateMappings);
        }
    }
}