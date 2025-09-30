using kandalaila.Models;
using System.Collections.Generic;

namespace kandalaila.ViewModels
{
    public class ReservationListViewModel
    {
        // List of reservations to display on Index page
        public IEnumerable<Reservation> Reservations { get; set; } = new List<Reservation>();
    }
}
