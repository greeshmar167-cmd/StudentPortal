using System;

namespace StudentPortalAPI.Models
{
    public class User
    {
        public int Id { get; set; }                      // Unique ID for each user
        public string FullName { get; set; }             // User full name
        public string Email { get; set; }                // Login email
        public string PasswordHash { get; set; }         // Encrypted password (not plain text!)
        public string Role { get; set; }                 // Admin / Teacher / Student
        public bool IsActive { get; set; } = true;       // User active/inactive
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow; // Created date
    }
}
