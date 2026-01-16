namespace Eccomerce.Models
{
    public class Role
    {
        public int RoleId { get; set; }
        public string RoleName { get; set; } = Roles.User.ToString();
        public User? User { get; set; }

        public int UserId { get; set; }

    }

    public enum Roles
    {
        User,
        Admin
    }


}
