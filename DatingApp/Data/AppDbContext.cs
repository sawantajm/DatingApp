using DatingApp.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace DatingApp.Data
{
    public class AppDbContext(DbContextOptions options) : DbContext (options)
    {
       public DbSet<AppUser> AppUsers { get; set; }
    }
}
