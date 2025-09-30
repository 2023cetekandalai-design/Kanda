using Microsoft.EntityFrameworkCore;
using kandalaila.Models;

namespace kandalaila.Data
{
    public class RestaurantReservationDBContext : DbContext
    {
        public DbSet<Restaurant> Restaurants { get; init; }
        public DbSet<Reservation> Reservations { get; init; }

        public RestaurantReservationDBContext(DbContextOptions<RestaurantReservationDBContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Restaurant>();
            modelBuilder.Entity<Reservation>();
        }
    }
}