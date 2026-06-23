using CommunityEventManagementSystem.Data.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CommunityEventManagementSystem.Data
{
  
        public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options)
        {
            public DbSet<Event> Events { get; set; }

            public DbSet<Participant> Participants { get; set; }

            public DbSet<Venue> Venues { get; set; }

            public DbSet<Activity> Activities { get; set; }

            public DbSet<Registration> Registrations { get; set; }



            protected override void OnModelCreating(
                ModelBuilder modelBuilder)
            {


                base.OnModelCreating(modelBuilder);



                // Event - Venue
                modelBuilder.Entity<Event>()

                .HasOne(e => e.Venue)

                .WithMany(v => v.Events)

                .HasForeignKey(e => e.VenueId)

                .OnDelete(DeleteBehavior.Cascade);



                // Registration - Event

                modelBuilder.Entity<Registration>()

                .HasOne(r => r.Event)

                .WithMany(e => e.Registrations)

                .HasForeignKey(r => r.EventId);



                // Registration - Participant

                modelBuilder.Entity<Registration>()

                .HasOne(r => r.Participant)

                .WithMany(p => p.Registrations)

                .HasForeignKey(r => r.ParticipantId);



                // Event - Activity Many to Many

                modelBuilder.Entity<Event>()

                .HasMany(e => e.Activities)

                .WithMany(a => a.Events)

                .UsingEntity(
                    "EventActivities"
                );


            }
        }
    }

