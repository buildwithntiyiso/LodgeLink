
using System;

namespace LodgeLink
{
    public class Booking
    {
        public int BookingId { get; set; }
        public int GuestId { get; set; }
        public int RoomId { get; set; }

        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }

        public int NumberOfGuests { get; set; }

        public decimal TotalAmount { get; set; }

        public string Status { get; set; } = "Confirmed";
        public string PaymentStatus { get; set; } = "Unpaid";
    }
}
