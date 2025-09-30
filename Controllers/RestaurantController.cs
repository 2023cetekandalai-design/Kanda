using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using kandalaila.Models;
using kandalaila.Services;

namespace kandalaila.Controllers
{
    public class RestaurantController : Controller
    {
        private readonly IRestaurantService _restaurantService;

        public RestaurantController(IRestaurantService restaurantService)
        {
            _restaurantService = restaurantService;
        }

        // Index
        public async Task<IActionResult> Index()
        {
            var restaurants = await _restaurantService.GetAllRestaurantsAsync();
            return View(restaurants);
        }

        // Add (GET)
        public IActionResult Add()
        {
            return View(new Restaurant());
        }

        // Add (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(Restaurant restaurant)
        {
            if (!ModelState.IsValid)
                return View(restaurant);

            await _restaurantService.AddRestaurantAsync(restaurant);
            return RedirectToAction(nameof(Index));
        }

        // Edit (GET)
        public async Task<IActionResult> Edit(string id)
        {
            if (string.IsNullOrEmpty(id) || !ObjectId.TryParse(id, out var objectId))
                return BadRequest("Invalid restaurant ID.");

            var restaurant = await _restaurantService.GetRestaurantByIdAsync(objectId);
            if (restaurant == null)
                return NotFound();

            return View(restaurant);
        }

        // Edit (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Restaurant restaurant)
        {
            if (!ModelState.IsValid)
                return View(restaurant);

            await _restaurantService.EditRestaurantAsync(restaurant);
            return RedirectToAction(nameof(Index));
        }

        // Delete (GET)
        public async Task<IActionResult> Delete(string id)
        {
            if (string.IsNullOrEmpty(id) || !ObjectId.TryParse(id, out var objectId))
                return BadRequest("Invalid restaurant ID.");

            var restaurant = await _restaurantService.GetRestaurantByIdAsync(objectId);
            if (restaurant == null)
                return NotFound();

            return View(restaurant);
        }

        // Delete (POST) - FIXED: renamed to DeleteConfirmed and passes ObjectId instead of Restaurant
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            if (string.IsNullOrEmpty(id) || !ObjectId.TryParse(id, out var objectId))
            {
                TempData["ErrorMessage"] = "Invalid Restaurant ID!";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var restaurant = await _restaurantService.GetRestaurantByIdAsync(objectId);
                if (restaurant == null)
                {
                    TempData["ErrorMessage"] = "Restaurant not found.";
                    return RedirectToAction(nameof(Index));
                }

                await _restaurantService.DeleteRestaurantAsync(objectId);
                TempData["RestaurantDeleted"] = "Restaurant deleted successfully";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Deleting the restaurant failed: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }
    }
}
