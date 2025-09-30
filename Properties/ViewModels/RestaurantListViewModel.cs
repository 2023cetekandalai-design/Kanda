using kandalaila.Models;
using System.Collections.Generic;

namespace kandalaila.ViewModels
{
    public class RestaurantListViewModel
    {
        public IEnumerable<Restaurant> Restaurants { get; set; } = new List<Restaurant>();
    }
}
