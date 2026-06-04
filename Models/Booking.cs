using System;

namespace TravelAgencySystem.Models
{
    public class Booking
    {
        public int BookingId { get; set; }
        public DateTime BookingDate { get; set; }
        public int NumberOfPeople { get; set; }

        public int CustomerId { get; set; }
        public int PackageId { get; set; }

        public Customer Customer { get; set; }
        public Package Package { get; set; }
    }
}