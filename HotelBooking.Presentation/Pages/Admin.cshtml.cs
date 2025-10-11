using HotelBooking.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.Presentation.Pages
{
    [Authorize(Roles = "Admin")]
    public class AdminModel : PageModel
    {
        private readonly HotelBookingContext _context;
        public AdminModel(HotelBookingContext context) => _context = context;

        public int TotalHotels { get; set; }
        public int TotalBookings { get; set; }

        public class BookingStat
        {
            public string HotelName { get; set; } = string.Empty;
            public int TotalBookedRooms { get; set; }
        }

        public List<BookingStat> BookingStats { get; set; } = new List<BookingStat>();
        public string ChartLabelsJson { get; set; } = "[]";
        public string ChartDataJson { get; set; } = "[]";

        public async Task OnGetAsync()
        {
            TotalHotels = await _context.Hotels.CountAsync();
            TotalBookings = await _context.Bookings.CountAsync();

            BookingStats = await _context.Bookings
                .Include(b => b.Room)
                .ThenInclude(r => r!.Hotel)
                .GroupBy(b => b.Room!.Hotel!.Name)
                .Select(g => new BookingStat
                {
                    HotelName = g.Key ?? "Невідомий готель",
                    TotalBookedRooms = g.Count()
                })
                .OrderByDescending(s => s.TotalBookedRooms)
                .Take(5)
                .ToListAsync();

            var labels = BookingStats.Select(s => s.HotelName).ToList();
            var data = BookingStats.Select(s => s.TotalBookedRooms).ToList();

            ChartLabelsJson = System.Text.Json.JsonSerializer.Serialize(labels);
            ChartDataJson = System.Text.Json.JsonSerializer.Serialize(data);
        }
    }
}