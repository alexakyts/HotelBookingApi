using HotelBooking.Domain.Entities;
using HotelBooking.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.Presentation.Pages
{
    [Authorize(Roles = "Client")]
    public class BookingsModel : PageModel
    {
        private readonly HotelBookingContext _context;
        private readonly UserManager<User> _userManager;

        public BookingsModel(HotelBookingContext context, UserManager<User> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public List<Booking> UserBookings { get; set; } = new List<Booking>();

        public async Task OnGetAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user != null)
            {
                UserBookings = await _context.Bookings
                    .Where(b => b.UserId == user.Id)
                    .Include(b => b.Room).ThenInclude(r => r.Hotel)
                    .OrderByDescending(b => b.BookingDate)
                    .ToListAsync();
            }
        }

        public async Task<IActionResult> OnPostCancelAsync(int bookingId)
        {
            var booking = await _context.Bookings.FindAsync(bookingId);
            var user = await _userManager.GetUserAsync(User);

            if (booking == null || booking.UserId != user.Id)
            {
                return NotFound();
            }

            _context.Bookings.Remove(booking);
            await _context.SaveChangesAsync();

            return RedirectToPage();
        }
    }
}