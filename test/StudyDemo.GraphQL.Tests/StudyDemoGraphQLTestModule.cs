using Abp.Modules;
using Abp.Reflection.Extensions;
using Castle.Windsor.MsDependencyInjection;
using Microsoft.Extensions.DependencyInjection;
using StudyDemo.Configure;
using StudyDemo.Startup;
using StudyDemo.Test.Base;

namespace StudyDemo.GraphQL.Tests
{
    [DependsOn(
        typeof(StudyDemoGraphQLModule),
        typeof(StudyDemoTestBaseModule))]
    public class StudyDemoGraphQLTestModule : AbpModule
    {
        public override void PreInitialize()
        {
            IServiceCollection services = new ServiceCollection();
            
            services.AddAndConfigureGraphQL();

            WindsorRegistrationHelper.CreateServiceProvider(IocManager.IocContainer, services);
        }

        public override void Initialize()
        {
            IocManager.RegisterAssemblyByConvention(typeof(StudyDemoGraphQLTestModule).GetAssembly());
        }
    }
}