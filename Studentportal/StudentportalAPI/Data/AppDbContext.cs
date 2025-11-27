using Microsoft.EntityFrameworkCore;
using StudentPortalAPI.Models;

namespace StudentPortalAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }   // This will create Users table in SQL
    }
        
    }