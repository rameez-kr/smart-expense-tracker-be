using SmartExpenseTracker.Domain.Enums;

namespace SmartExpenseTracker.Application.DTOs
{
    public class ProfileDto
    {
        public int UserId { get; set; }
        public string Email { get; set; }=string.Empty;
        public string Name { get; set; }=string.Empty;
        public UserRole  Role { get; set; }
    }
}
