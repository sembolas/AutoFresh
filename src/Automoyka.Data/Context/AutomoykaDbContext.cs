using Automoyka.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace Automoyka.Data.Context;

public class AutomoykaDbContext : DbContext
{
    public AutomoykaDbContext(DbContextOptions<AutomoykaDbContext> options)
        : base(options)
    {
    }

    public DbSet<Role> Roles => Set<Role>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Client> Clients => Set<Client>();
    public DbSet<Brand> Brands => Set<Brand>();
    public DbSet<Model> Models => Set<Model>();
    public DbSet<Car> Cars => Set<Car>();
    public DbSet<Service> Services => Set<Service>();
    public DbSet<Post> Posts => Set<Post>();
    public DbSet<CancelReason> CancelReasons => Set<CancelReason>();
    public DbSet<Booking> Bookings => Set<Booking>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AutomoykaDbContext).Assembly);
    }
}
