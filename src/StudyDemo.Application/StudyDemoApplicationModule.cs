using Abp.AutoMapper;
using Abp.Modules;
using Abp.Reflection.Extensions;
using StudyDemo.Authorization;

namespace StudyDemo
{
    /// <summary>
    /// Application layer module of the application.
    /// </summary>
    [DependsOn(
        typeof(StudyDemoApplicationSharedModule),
        typeof(StudyDemoCoreModule)
        )]
    public class StudyDemoApplicationModule : AbpModule
    {
        public override void PreInitialize()
        {
            //Adding authorization providers
            Configuration.Authorization.Providers.Add<AppAuthorizationProvider>();

            //Adding custom AutoMapper configuration
            Configuration.Modules.AbpAutoMapper().Configurators.Add(CustomDtoMapper.CreateMappings);
        }

        public override void Initialize()
        {
            IocManager.RegisterAssemblyByConvention(typeof(StudyDemoApplicationModule).GetAssembly());
        }
    }
}