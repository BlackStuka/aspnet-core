using Abp.AutoMapper;
using StudyDemo.Authorization.Users.Dto;

namespace StudyDemo.Mobile.MAUI.Models.User
{
    [AutoMapFrom(typeof(CreateOrUpdateUserInput))]
    public class UserCreateOrUpdateModel : CreateOrUpdateUserInput
    {

    }
}
