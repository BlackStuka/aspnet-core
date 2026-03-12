using Abp.AspNetCore.Mvc.Authorization;
using StudyDemo.Authorization;
using StudyDemo.Storage;
using Abp.BackgroundJobs;

namespace StudyDemo.Web.Controllers
{
    [AbpMvcAuthorize(AppPermissions.Pages_Administration_Users)]
    public class UsersController : UsersControllerBase
    {
        public UsersController(IBinaryObjectManager binaryObjectManager, IBackgroundJobManager backgroundJobManager)
            : base(binaryObjectManager, backgroundJobManager)
        {
        }
    }
}