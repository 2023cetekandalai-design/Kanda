using MongoDB.Bson;
using kandalaila.Models;

namespace kandalaila.Services
{
    public interface IRestaurantService
    {
        Task<IEnumerable<Restaurant>> GetAllRestaurantsAsync();
        Task<Restaurant?> GetRestaurantByIdAsync(ObjectId id);
        Task AddRestaurantAsync(Restaurant restaurant);
        Task EditRestaurantAsync(Restaurant restaurant);
        Task DeleteRestaurantAsync(ObjectId restaurantId);
    }
}
