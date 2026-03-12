using Abp.Application.Services;
using Abp.Application.Services.Dto;
using StudyDemo.Authorization.Permissions.Dto;

namespace StudyDemo.Authorization.Permissions
{
    public interface IPermissionAppService : IApplicationService
    {
        ListResultDto<FlatPermissionWithLevelDto> GetAllPermissions();
    }
}
