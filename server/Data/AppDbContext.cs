using Microsoft.AspNetCore.DataProtection.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
namespace Server.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options), IDataProtectionKeyContext
  {
      public DbSet<User> Users => Set<User>();

      public DbSet<DataProtectionKey> DataProtectionKeys => Set<DataProtectionKey>();

      protected override void OnModelCreating(ModelBuilder b)
      {
          b.Entity<User>().HasIndex(u => u.Email).IsUnique();
      }
  }
