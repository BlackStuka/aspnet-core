using Abp.Authorization;
using StudyDemo.Authorization.Roles;
using StudyDemo.Authorization.Users;

namespace StudyDemo.Authorization
{
    public class PermissionChecker : PermissionChecker<Role, User>
    {
        public PermissionChecker(UserManager userManager)
            : base(userManager)
        {

        }
    }
}
