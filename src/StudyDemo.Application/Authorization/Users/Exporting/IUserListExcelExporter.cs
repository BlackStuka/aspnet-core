using System.Collections.Generic;
using StudyDemo.Authorization.Users.Dto;
using StudyDemo.Dto;

namespace StudyDemo.Authorization.Users.Exporting
{
    public interface IUserListExcelExporter
    {
        FileDto ExportToFile(List<UserListDto> userListDtos);
    }
}