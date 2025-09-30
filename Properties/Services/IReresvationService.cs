using MongoDB.Bson;
using kandalaila.Models;

namespace kandalaila.Services
{
    public interface IReservationService
    {
        Task<IEnumerable<Reservation>> GetAllReservationsAsync();
        Task<Reservation?> GetReservationByIdAsync(ObjectId id);
        Task AddReservationAsync(Reservation newReservation);
        Task EditReservationAsync(Reservation updatedReservation);
        Task DeleteReservationAsync(Reservation reservationToDelete);
    }
}
