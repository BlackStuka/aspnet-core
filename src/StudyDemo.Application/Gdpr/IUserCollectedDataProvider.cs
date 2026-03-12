using System.Collections.Generic;
using System.Threading.Tasks;
using Abp;
using StudyDemo.Dto;

namespace StudyDemo.Gdpr
{
    public interface IUserCollectedDataProvider
    {
        Task<List<FileDto>> GetFiles(UserIdentifier user);
    }
}
