using System.Collections.Generic;
using StudyDemo.Authorization.Users.Importing.Dto;
using StudyDemo.Dto;

namespace StudyDemo.Authorization.Users.Importing
{
    public interface IInvalidUserExporter
    {
        FileDto ExportToFile(List<ImportUserDto> userListDtos);
    }
}
