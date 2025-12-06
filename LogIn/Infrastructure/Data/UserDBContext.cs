using Microsoft.EntityFrameworkCore;
using LogIn.Entities.Models;
using LogIn.Application.Helper;
namespace LogIn.Infrastructure.Data
{
    public class UserDBContext(DbContextOptions<UserDBContext> options) : DbContext(options)
    {
        public DbSet<User> Users { get; set; }
        public DbSet<UserDetails> UserDetails { get; set; }
        public DbSet<Address> addresses { get; set; }
        override protected void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>()
              .HasOne(u => u.UserDetails)
              .WithOne(ud => ud.User)
              .HasForeignKey<UserDetails>(ud => ud.UserId);

            modelBuilder.Entity<User>()
                .HasOne(u => u.Address)
                .WithOne(a => a.User)
                .HasForeignKey<Address>(a => a.UserId);
        }
        public DbSet<LogIn.Application.Helper.RegistrationCTO> RegistrationCTO { get; set; } = default!;
    }
}
