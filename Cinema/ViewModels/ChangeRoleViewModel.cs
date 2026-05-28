using Microsoft.AspNetCore.Identity;

namespace Cinema.ViewModels
{
    public class ChangeRoleViewModel
    {
        public string UserId { get; set; }
        public string UserEmail { get; set; }
        public List<IdentityRole> AllRoles { get; set; }
        public string UserRole { get; set; } // Тут буде зберігатися поточна роль (одна)

        public ChangeRoleViewModel()
        {
            AllRoles = new List<IdentityRole>();
        }
    }
}
