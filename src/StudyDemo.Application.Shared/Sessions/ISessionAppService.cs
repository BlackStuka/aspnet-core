using System.Threading.Tasks;
using Abp.Application.Services;
using StudyDemo.Sessions.Dto;

namespace StudyDemo.Sessions
{
    public interface ISessionAppService : IApplicationService
    {
        Task<GetCurrentLoginInformationsOutput> GetCurrentLoginInformations();

        Task<UpdateUserSignInTokenOutput> UpdateUserSignInToken();
    }
}
