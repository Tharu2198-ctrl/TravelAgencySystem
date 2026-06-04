using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using TravelAgencySystem.Models;

namespace TravelAgencySystem.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Package> Packages { get; set; }

        public DbSet<Destination> Destinations { get; set; }

        public DbSet<Booking> Bookings { get; set; }

        public DbSet<Customer> Customers { get; set; }
        public DbSet<User> Users { get; set; }
    }
}