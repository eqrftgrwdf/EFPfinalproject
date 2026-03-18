namespace Bookstore.Data.Entity
{
    public enum UserRole
    {
        Admin,
        Staff
    }
    public class User
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Login { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public UserRole Role { get; set; } = UserRole.Staff;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public override string ToString()
        {
            return $"{Id} | {Login} | Role: {Role} | Created: {CreatedAt:dd.MM.yyyy}";
        }
    }
}