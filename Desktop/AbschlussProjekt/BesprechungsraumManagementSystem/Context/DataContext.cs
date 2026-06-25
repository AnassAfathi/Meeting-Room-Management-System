using Microsoft.EntityFrameworkCore;
using BesprechungsraumManagementSystem.Entities;

namespace BesprechungsraumManagementSystem.Context
{
    public class DataContext : DbContext
    {
        public DataContext(DbContextOptions<DataContext> options) : base(options) { }

        public DbSet<User> Users => Set<User>();
        public DbSet<Role> Roles => Set<Role>();
        public DbSet<UserRole> UserRoles => Set<UserRole>();
        public DbSet<Room> Rooms => Set<Room>();
        public DbSet<Reservation> Reservations => Set<Reservation>();
        public DbSet<MaintenanceWindow> MaintenanceWindows => Set<MaintenanceWindow>();
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // --- User ---
            modelBuilder.Entity<User>().HasIndex(u => u.UserName).IsUnique();
            modelBuilder.Entity<User>().HasIndex(u => u.Email).IsUnique();

            // --- UserRole ---
            modelBuilder.Entity<UserRole>()
                .HasKey(ur => new { ur.UserId, ur.RoleId });

            modelBuilder.Entity<UserRole>()
                .HasOne(ur => ur.User)
                .WithMany(u => u.UserRoles)
                .HasForeignKey(ur => ur.UserId);
            modelBuilder.Entity<UserRole>()
                .HasOne(ur => ur.Role)
                .WithMany(r => r.UserRoles)
                .HasForeignKey(ur => ur.RoleId);

            // --- Reservation ---
            modelBuilder.Entity<Reservation>()
               .Property(r => r.Status)
               .HasConversion<string>();

            modelBuilder.Entity<Reservation>()
                .HasIndex(r => new { r.RoomId, r.StartTime, r.EndTime });

            modelBuilder.Entity<Reservation>()
                .HasOne(r => r.User)
                .WithMany(u => u.Reservations)
                .HasForeignKey(r => r.UserId);

            modelBuilder.Entity<Reservation>()
                .HasOne(r => r.Room)
                .WithMany(room => room.Reservations)
                .HasForeignKey(r => r.RoomId);

            modelBuilder.Entity<MaintenanceWindow>()
                .HasOne(m => m.Room)
                .WithMany(room => room.MaintenanceWindows)
                .HasForeignKey(m => m.RoomId);

            modelBuilder.Entity<MaintenanceWindow>()
                .HasIndex(m => new { m.RoomId, m.StartDate, m.EndDate });

            modelBuilder.Entity<Room>()
                .HasIndex(r => r.RoomCode)
                .IsUnique();
        }
    }
}
