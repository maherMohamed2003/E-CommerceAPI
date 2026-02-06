namespace E_CommerceApi.Models
{
    public class Role
    {
        public string RoleName { get; set; }
        public int UserId { get; set; }
        public User User { get; set; }
    }
}
