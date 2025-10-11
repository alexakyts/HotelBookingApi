using HotelBooking.Domain.Entities;
using HotelBooking.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.Presentation.Pages
{
    [Authorize(Roles = "Admin")]
    public class AdminBookingsModel : PageModel
    {
        private readonly HotelBookingContext _context;
        public AdminBookingsModel(HotelBookingContext context)
        {
            _context = context;
        }

        public List<Booking> AllBookings { get; set; } = new List<Booking>();

        [TempData]
        public string StatusMessage { get; set; } = string.Empty;

        public async Task OnGetAsync()
        {
            AllBookings = await _context.Bookings
                .Include(b => b.User)
                .Include(b => b.Room).ThenInclude(r => r.Hotel)
                .OrderByDescending(b => b.BookingDate)
                .ToListAsync();
        }

        public async Task<IActionResult> OnPostCancelAsync(int bookingId)
        {
            var booking = await _context.Bookings.FindAsync(bookingId);

            if (booking == null)
            {
                StatusMessage = $" Помилка: Бронювання #{bookingId} не знайдено";
                return RedirectToPage();
            }

            _context.Bookings.Remove(booking);
            await _context.SaveChangesAsync();

            StatusMessage = $" Бронювання #{bookingId} успішно скасовано";
            return RedirectToPage();
        }
    }
}