using Abp.AspNetCore.Mvc.Authorization;
using StudyDemo.Authorization.Users.Profile;
using StudyDemo.Graphics;
using StudyDemo.Storage;

namespace StudyDemo.Web.Controllers
{
    [AbpMvcAuthorize]
    public class ProfileController : ProfileControllerBase
    {
        public ProfileController(
            ITempFileCacheManager tempFileCacheManager,
            IProfileAppService profileAppService,
            IImageValidator imageValidator) :
            base(tempFileCacheManager, profileAppService, imageValidator)
        {
        }
    }
}