using kandalaila.Models;
using System.Collections.Generic;

namespace kandalaila.ViewModels
{
    public class ReservationAddViewModel
    {
        public List<Restaurant> Restaurants { get; set; } = new();

        public Reservation Reservation { get; set; } = new Reservation();
    }
}