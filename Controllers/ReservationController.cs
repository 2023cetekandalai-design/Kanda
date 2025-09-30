using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using kandalaila.Models;
using kandalaila.Services;
using kandalaila.ViewModels;

namespace kandalaila.Controllers
{
    public class ReservationController : Controller
    {
        private readonly IReservationService _reservationService;
        private readonly IRestaurantService _restaurantService;

        public ReservationController(IReservationService reservationService, IRestaurantService restaurantService)
        {
            _reservationService = reservationService;
            _restaurantService = restaurantService;
        }

        // Index (list all reservations)
        public async Task<IActionResult> Index()
        {
            var viewModel = new ReservationListViewModel
            {
                Reservations = await _reservationService.GetAllReservationsAsync()
            };
            return View(viewModel); // View expects model type ReservationListViewModel
        }

        // Add (GET)
        public async Task<IActionResult> Add(string restaurantId)
        {
            if (string.IsNullOrEmpty(restaurantId) || !ObjectId.TryParse(restaurantId, out var objectId))
                return BadRequest("Invalid restaurant ID.");

            var selectedRestaurant = await _restaurantService.GetRestaurantByIdAsync(objectId);
            if (selectedRestaurant == null)
                return NotFound();

            var reservationAddViewModel = new ReservationAddViewModel
            {
                Restaurants = new List<Restaurant> { selectedRestaurant }, // Dropdown can still work
                Reservation = new Reservation
                {
                    RestaurantId = selectedRestaurant.Id,
                    RestaurantName = selectedRestaurant.Name,
                    Date = DateTime.UtcNow
                }
            };

            return View(reservationAddViewModel); // View expects model type ReservationAddViewModel
        }

        // Add (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(ReservationAddViewModel reservationAddViewModel)
        {
            if (!ModelState.IsValid)
                return View(reservationAddViewModel);

            var newReservation = new Reservation
            {
                RestaurantId = reservationAddViewModel.Reservation.RestaurantId,
                Date = reservationAddViewModel.Reservation.Date,
                RestaurantName = reservationAddViewModel.Reservation.RestaurantName
            };

            await _reservationService.AddReservationAsync(newReservation);
            return RedirectToAction(nameof(Index));
        }

        // Edit (GET)
        public async Task<IActionResult> Edit(string id)
        {
            if (string.IsNullOrEmpty(id) || !ObjectId.TryParse(id, out var objectId))
                return BadRequest("Invalid reservation ID.");

            var reservation = await _reservationService.GetReservationByIdAsync(objectId);
            if (reservation == null)
                return NotFound();

            return View(reservation); // View expects model type Reservation
        }

        // Edit (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Reservation reservation)
        {
            if (!ModelState.IsValid)
                return View(reservation);

            var existingReservation = await _reservationService.GetReservationByIdAsync(reservation.Id);
            if (existingReservation == null)
            {
                ModelState.AddModelError("", $"Reservation with ID {reservation.Id} not found.");
                return View(reservation);
            }

            await _reservationService.EditReservationAsync(reservation);
            return RedirectToAction(nameof(Index));
        }

        // Delete (GET)
        public async Task<IActionResult> Delete(string id)
        {
            if (string.IsNullOrEmpty(id) || !ObjectId.TryParse(id, out var objectId))
                return BadRequest("Invalid reservation ID.");

            var reservation = await _reservationService.GetReservationByIdAsync(objectId);
            if (reservation == null)
                return NotFound();

            return View(reservation); // View expects model type Reservation
        }

        // Delete (POST) - renamed to DeleteConfirmed
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            if (string.IsNullOrEmpty(id) || !ObjectId.TryParse(id, out var objectId))
            {
                TempData["ErrorMessage"] = "Invalid Reservation ID!";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var existingReservation = await _reservationService.GetReservationByIdAsync(objectId);
                if (existingReservation == null)
                {
                    TempData["ErrorMessage"] = "Reservation not found.";
                    return RedirectToAction(nameof(Index));
                }

                await _reservationService.DeleteReservationAsync(existingReservation);
                TempData["ReservationDeleted"] = "Reservation deleted successfully";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Deleting the reservation failed: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }
    }
}
