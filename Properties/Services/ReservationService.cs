using kandalaila.Data;
using kandalaila.Models;
using Microsoft.EntityFrameworkCore;
using MongoDB.Bson;

namespace kandalaila.Services
{
    public class ReservationService : IReservationService
    {
        private readonly RestaurantReservationDBContext _restaurantDbContext;

        public ReservationService(RestaurantReservationDBContext restaurantDbContext)
        {
            _restaurantDbContext = restaurantDbContext;
        }

        public async Task AddReservationAsync(Reservation newReservation)
        {
            var bookedRestaurant = await _restaurantDbContext.Restaurants
                .FirstOrDefaultAsync(c => c.Id == newReservation.RestaurantId);

            if (bookedRestaurant == null)
            {
                throw new ArgumentException("The restaurant to be reserved cannot be found.");
            }

            newReservation.RestaurantName = bookedRestaurant.Name;

            await _restaurantDbContext.Reservations.AddAsync(newReservation);
            await _restaurantDbContext.SaveChangesAsync();
        }

        public async Task DeleteReservationAsync(Reservation reservation)
        {
            var reservationToDelete = await _restaurantDbContext.Reservations
                .FirstOrDefaultAsync(b => b.Id == reservation.Id);

            if (reservationToDelete != null)
            {
                _restaurantDbContext.Reservations.Remove(reservationToDelete);
                await _restaurantDbContext.SaveChangesAsync();
            }
            else
            {
                throw new ArgumentException("The reservation to delete cannot be found.");
            }
        }

        public async Task EditReservationAsync(Reservation updatedReservation)
        {
            var reservationToUpdate = await _restaurantDbContext.Reservations
                .FirstOrDefaultAsync(b => b.Id == updatedReservation.Id);

            if (reservationToUpdate != null)
            {
                reservationToUpdate.Date = updatedReservation.Date;
                _restaurantDbContext.Reservations.Update(reservationToUpdate);
                await _restaurantDbContext.SaveChangesAsync();
            }
            else
            {
                throw new ArgumentException("Reservation to be updated cannot be found.");
            }
        }

        public async Task<IEnumerable<Reservation>> GetAllReservationsAsync()
        {
            return await _restaurantDbContext.Reservations
                .OrderBy(b => b.Date)
                .Take(20)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Reservation?> GetReservationByIdAsync(ObjectId id)
        {
            return await _restaurantDbContext.Reservations
                .AsNoTracking()
                .FirstOrDefaultAsync(b => b.Id == id);
        }
    }
}
