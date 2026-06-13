namespace Virtual_Account_Management_API.VirtualAccount.Domain.Entities
{
    public class Role
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public bool IsActive { get; set; }
        public string? Permissions { get; set; }
        public ICollection<User> Users { get; set; }
    }
}
