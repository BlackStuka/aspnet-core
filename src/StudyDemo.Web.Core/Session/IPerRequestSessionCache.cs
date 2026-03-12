using System.Threading.Tasks;
using StudyDemo.Sessions.Dto;

namespace StudyDemo.Web.Session
{
    public interface IPerRequestSessionCache
    {
        Task<GetCurrentLoginInformationsOutput> GetCurrentLoginInformationsAsync();
    }
}
