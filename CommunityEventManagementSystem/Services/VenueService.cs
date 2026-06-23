using CommunityEventManagementSystem.Data;
using CommunityEventManagementSystem.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace CommunityEventManagementSystem.Services
{
    public class VenueService
    {
        IDbContextFactory<ApplicationDbContext> contextFactory;



        public VenueService(
        IDbContextFactory<ApplicationDbContext> contextFactory)
        {

            this.contextFactory = contextFactory;

        }





        public void Add(Venue record)
        {

            using (var context = contextFactory.CreateDbContext())
            {

                context.Venues.Add(record);

                context.SaveChanges();

            }

        }





        public List<Venue> GetList()
        {

            using (var context = contextFactory.CreateDbContext())
            {

                return context.Venues.ToList();

            }

        }





        public Venue? GetByID(int id)
        {

            using (var context = contextFactory.CreateDbContext())
            {

                return context.Venues

                .SingleOrDefault(x => x.VenueId == id);

            }

        }





        public void Delete(int id)
        {

            var record = GetByID(id);


            if (record == null)
            {

                throw new Exception(
                "Venue not found");

            }


            using (var context = contextFactory.CreateDbContext())
            {

                context.Venues.Remove(record);

                context.SaveChanges();

            }


        }
        public void Update(Venue record)
        {

            using (var context = contextFactory.CreateDbContext())
            {

                context.Venues.Update(record);

                context.SaveChanges();

            }

        }
    }
}
