
using System;

namespace LodgeLink
{
    public class Payment
    {
        public int PaymentId { get; set; }

        public int BookingId { get; set; }

        public decimal Amount { get; set; }

        public DateTime PaymentDate { get; set; }

        public string PaymentMethod { get; set; }

        public string ReferenceNumber { get; set; }

        public string Status { get; set; }

        public Payment()
        {
            PaymentDate = DateTime.Now;
            Status = "Completed";
        }
    }
}
