using System.Threading.Tasks;
using Abp.Application.Services;
using StudyDemo.Editions.Dto;
using StudyDemo.MultiTenancy.Dto;

namespace StudyDemo.MultiTenancy
{
    public interface ITenantRegistrationAppService: IApplicationService
    {
        Task<RegisterTenantOutput> RegisterTenant(RegisterTenantInput input);

        Task<EditionsSelectOutput> GetEditionsForSelect();

        Task<EditionSelectDto> GetEdition(int editionId);
    }
}