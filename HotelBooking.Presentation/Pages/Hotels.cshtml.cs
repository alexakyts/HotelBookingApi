using HotelBooking.Domain.Entities;
using HotelBooking.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace HotelBooking.Presentation.Pages
{
    [Authorize(Roles = "Client")]
    public class HotelsModel : PageModel
    {
        private readonly HotelBookingContext _context;
        private readonly UserManager<User> _userManager;

        public HotelsModel(HotelBookingContext context, UserManager<User> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public class SearchInputModel
        {
            public string? HotelName { get; set; }

            [Required(ErrorMessage = "Вкажіть дату заїзду")]
            [DataType(DataType.Date)]
            public DateTime CheckInDate { get; set; } = DateTime.Today.Date;

            [Required(ErrorMessage = "Вкажіть дату виїзду")]
            [DataType(DataType.Date)]
            public DateTime CheckOutDate { get; set; } = DateTime.Today.AddDays(1).Date;
        }

        [BindProperty(SupportsGet = true)]
        public SearchInputModel Search { get; set; } = new SearchInputModel();

        [TempData]
        public string StatusMessage { get; set; } = string.Empty;

        public List<Room> AvailableRooms { get; set; } = new List<Room>();
        public bool IsSearchAttempted { get; set; } = false;

        public async Task OnGetAsync()
        {
            if (Search.CheckInDate < DateTime.Today.Date || Search.CheckOutDate <= Search.CheckInDate)
            {
                if (Search.CheckInDate != default)
                {
                    ModelState.AddModelError(string.Empty, "Дати пошуку некоректні");
                }
                Search.CheckInDate = DateTime.Today.Date;
                Search.CheckOutDate = DateTime.Today.AddDays(1).Date;
                return;
            }

            IsSearchAttempted = true;

            var bookedRoomIds = await _context.Bookings
                .Where(b => b.CheckInDate < Search.CheckOutDate && b.CheckOutDate > Search.CheckInDate)
                .Select(b => b.RoomId)
                .Distinct()
                .ToListAsync();

            var query = _context.Rooms
                .Include(r => r.Hotel)
                .Where(r => !bookedRoomIds.Contains(r.Id));

            if (!string.IsNullOrEmpty(Search.HotelName))
            {
                query = query.Where(r => r.Hotel.Name.Contains(Search.HotelName));
            }

            AvailableRooms = await query.ToListAsync();
        }

        public async Task<IActionResult> OnPostBookAsync(int roomId, DateTime checkIn, DateTime checkOut)
        {
            var room = await _context.Rooms.FindAsync(roomId);
            var user = await _userManager.GetUserAsync(User);

            var isRoomBooked = await _context.Bookings
                .AnyAsync(b => b.RoomId == roomId &&
                               b.CheckInDate < checkOut &&
                               b.CheckOutDate > checkIn);

            if (room == null || user == null || isRoomBooked)
            {
                StatusMessage = " Помилка: Номер вже заброньовано або не знайдено";
                return RedirectToPage();
            }

            var newBooking = new Booking
            {
                RoomId = roomId,
                UserId = user.Id,
                CheckInDate = checkIn,
                CheckOutDate = checkOut,
                BookingDate = DateTime.Now
            };

            _context.Bookings.Add(newBooking);
            await _context.SaveChangesAsync();

            StatusMessage = $" Номер #{roomId} успішно заброньовано з {checkIn.ToShortDateString()} по {checkOut.ToShortDateString()}!";
            return RedirectToPage();
        }
    }
}