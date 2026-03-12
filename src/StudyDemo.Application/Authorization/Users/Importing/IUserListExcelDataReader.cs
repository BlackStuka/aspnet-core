using System.Collections.Generic;
using StudyDemo.Authorization.Users.Importing.Dto;
using Abp.Dependency;

namespace StudyDemo.Authorization.Users.Importing
{
    public interface IUserListExcelDataReader: ITransientDependency
    {
        List<ImportUserDto> GetUsersFromExcel(byte[] fileBytes);
    }
}
