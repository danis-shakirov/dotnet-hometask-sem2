using Microsoft.EntityFrameworkCore;
using WebApi.Entities;

namespace WebApi;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("users");

            entity.Property(u => u.Id).ValueGeneratedOnAdd().HasColumnName("user_id");
            entity.Property(u => u.Name).IsRequired().HasMaxLength(100).HasColumnName("user_name");
            entity.Property(u => u.Email).IsRequired().HasMaxLength(200).HasColumnName("user_email");
            entity.Property(u => u.Gender).HasConversion<string>().HasColumnName("user_gender");

            entity.HasKey(u => u.Id);
            entity.HasIndex(u => u.Email).IsUnique();

            entity.HasData(new User
            {
                Id = 1,
                Name = "admin",
                Email = "admin@gmail.com",
                Gender = Gender.Male,
                DateOfBirth = new DateOnly(2005, 8, 19)
            });
        });
    }
}
