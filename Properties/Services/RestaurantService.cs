using Microsoft.EntityFrameworkCore;
using MongoDB.Bson;
using kandalaila.Models;
using kandalaila.Data;

namespace kandalaila.Services
{
    public class RestaurantService : IRestaurantService
    {
        private readonly RestaurantReservationDBContext _dbContext;

        public RestaurantService(RestaurantReservationDBContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task AddRestaurantAsync(Restaurant restaurant)
        {
            await _dbContext.Restaurants.AddAsync(restaurant);
            await _dbContext.SaveChangesAsync();
        }

        public async Task DeleteRestaurantAsync(ObjectId restaurantId)
        {
            var restaurantToDelete = await _dbContext.Restaurants
                .FirstOrDefaultAsync(c => c.Id == restaurantId);

            if (restaurantToDelete is null)
            {
                throw new ArgumentException("Restaurant to delete cannot be found.");
            }

            _dbContext.Restaurants.Remove(restaurantToDelete);
            await _dbContext.SaveChangesAsync();
        }

        public async Task EditRestaurantAsync(Restaurant restaurant)
        {
            var restaurantToUpdate = await _dbContext.Restaurants
                .FirstOrDefaultAsync(c => c.Id == restaurant.Id);

            if (restaurantToUpdate is null)
            {
                throw new ArgumentException("Restaurant to update cannot be found.");
            }

            restaurantToUpdate.Name = restaurant.Name;
            restaurantToUpdate.Cuisine = restaurant.Cuisine;
            restaurantToUpdate.Borough = restaurant.Borough;

            _dbContext.Restaurants.Update(restaurantToUpdate);
            await _dbContext.SaveChangesAsync();
        }

        public async Task<IEnumerable<Restaurant>> GetAllRestaurantsAsync()
        {
            return await _dbContext.Restaurants
                .OrderByDescending(c => c.Id)
                .Take(20)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Restaurant?> GetRestaurantByIdAsync(ObjectId id)
        {
            return await _dbContext.Restaurants
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == id);
        }
    }
}
