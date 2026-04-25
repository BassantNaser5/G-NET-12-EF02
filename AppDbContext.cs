using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assignment02.Classes;

namespace Assignment02
{
    internal class AppDbContext : DbContext
    {
        override protected void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server= . ;Database= EF_EventHub ;Trusted_Connection=True ;TrustServerCertificate=True;");
        }

            public DbSet<Event> Events { get; set; }
            public DbSet<Attendee> Attendees { get; set; }
            public DbSet<Badge> Badges { get; set; }
            public DbSet<Organizer> Organizers { get; set; }
            public DbSet<Profile> Profiles { get; set; }

    }
}
